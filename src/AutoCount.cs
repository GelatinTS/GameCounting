// Counts deaths in supported games. It only READS the game (memory or save file) and never writes to it.
// Silksong runs on Unity with the Mono runtime. Mono keeps the names of classes and fields in memory, so the
// value is found by name (HeroController._instance.cState.dead) and normal game updates do not break it.
// A new Unity version can move the numbers in "Mono layout" below: dev/tests/auto.ps1 shows that at once.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public enum AutoState { NoGame, Linking, Counting, Failed }

public class MonoReader : IDisposable
{
    [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr OpenProcess(int access, bool inherit, int pid);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll")] static extern bool ReadProcessMemory(IntPtr h, IntPtr at, byte[] buf, IntPtr size, out IntPtr read);

    // Mono layout, 64-bit
    const int AsmName = 0x10, AsmImage = 0x60, HashSize = 0x18, HashTable = 0x20;
    const int ClsParent = 0x30, ClsName = 0x48, ClsVtSize = 0x5C, ClsFields = 0x98, ClsRuntime = 0xD0, ClsFieldCount = 0x100, ClsNext = 0x108;
    const int FieldSize = 0x20, FieldName = 0x8, FieldOffset = 0x18;
    // these two are different in older Unity versions (Hollow Knight has had both)
    public static readonly int[] ClassesAt = { 0x4D0, 0x4C0 }, MethodsAt = { 0x48, 0x40 };

    readonly IntPtr h;
    public MonoReader(int pid)
    {
        h = OpenProcess(0x0010 | 0x1000, false, pid); // read memory + query, nothing else
        if (h == IntPtr.Zero) throw new Win32Exception();
    }
    public void Dispose() { CloseHandle(h); }

    byte[] Bytes(long at, int n)
    {
        var b = new byte[n]; IntPtr got;
        return at > 0xFFFF && ReadProcessMemory(h, new IntPtr(at), b, new IntPtr(n), out got) && got.ToInt64() == n ? b : null;
    }
    public long Ptr(long at) { var b = Bytes(at, 8); return b == null ? 0 : BitConverter.ToInt64(b, 0); }
    int Int(long at) { var b = Bytes(at, 4); return b == null ? 0 : BitConverter.ToInt32(b, 0); }
    public int Byte(long at) { var b = Bytes(at, 1); return b == null ? -1 : b[0]; }
    bool Is(long at, string s)
    {
        var b = Bytes(at, s.Length + 1);
        return b != null && b[s.Length] == 0 && Encoding.ASCII.GetString(b, 0, s.Length) == s;
    }

    long Export(long mod, string name)
    {
        long dir = mod + Int(mod + Int(mod + 0x3C) + 0x88);
        int n = Int(dir + 0x18);
        long funcs = mod + Int(dir + 0x1C), names = mod + Int(dir + 0x20), ords = mod + Int(dir + 0x24);
        for (int i = 0; i < n && i < 20000; i++)
            if (Is(mod + Int(names + i * 4), name)) return mod + Int(funcs + (Int(ords + i * 2) & 0xFFFF) * 4);
        return 0;
    }

    // The loaded code of the game (MonoImage), or 0 while the game still starts.
    public long FindImage(long monoModule, string assembly)
    {
        long f = Export(monoModule, "mono_get_root_domain");
        var code = Bytes(f, 7);
        if (code == null || code[0] != 0x48 || code[1] != 0x8B || code[2] != 0x05) return 0; // mov rax,[rip+x]
        long domain = Ptr(f + 7 + BitConverter.ToInt32(code, 3));
        for (int o = 0x40; domain != 0 && o < 0x180; o += 8) // the list of assemblies is one of these fields
        {
            long node = Ptr(domain + o);
            for (int i = 0; node != 0 && i < 500; i++, node = Ptr(node + 8))
            {
                long asm = Ptr(node), name = asm == 0 ? 0 : Ptr(asm + AsmName);
                if (name == 0) break;
                if (Is(name, assembly)) return Ptr(asm + AsmImage);
            }
        }
        return 0;
    }

    // 0 until the game uses the class for the first time
    public long FindClass(long image, string name, int ImgClasses)
    {
        int size = Int(image + ImgClasses + HashSize);
        long table = Ptr(image + ImgClasses + HashTable);
        if (table == 0 || size <= 0 || size > 1000000) return 0;
        var buckets = Bytes(table, size * 8);
        for (int i = 0; buckets != null && i < size; i++)
        {
            long c = BitConverter.ToInt64(buckets, i * 8);
            for (int k = 0; c != 0 && k < 10000; k++, c = Ptr(c + ClsNext))
                if (Is(Ptr(c + ClsName), name)) return c;
        }
        return 0;
    }
    public int Offset(long cls, string field)
    {
        long fields = Ptr(cls + ClsFields);
        int n = Int(cls + ClsFieldCount);
        for (int i = 0; fields != 0 && i < n && i < 10000; i++)
            if (Is(Ptr(fields + i * FieldSize + FieldName), field)) return Int(fields + i * FieldSize + FieldOffset);
        return -1;
    }
    public long Statics(long cls, int VtMethods)
    {
        long info = Ptr(cls + ClsRuntime), vt = info == 0 ? 0 : Ptr(info + 8);
        return vt == 0 ? 0 : Ptr(vt + VtMethods + Int(cls + ClsVtSize) * 8);
    }
}

// Watches for a game on its own thread. Both events come from that thread.
public abstract class Watcher
{
    public event Action Died;
    public event Action<AutoState> StateChanged;
    public event Action<string> Opened; // gets the program file of the game
    protected AutoState state = AutoState.NoGame;
    readonly string process;
    protected Watcher(string processName) { process = processName; }

    // Nothing runs while no game is open: a watcher has no thread of its own until its game comes to the front.
    // App.cs hears from Windows when any window comes to the front and calls Front with its program name, so the
    // cost is the same for 10 games or 10,000 (the old way looked at every program each second, once per game).
    static readonly Dictionary<string, List<Watcher>> byName = new Dictionary<string, List<Watcher>>(StringComparer.OrdinalIgnoreCase);
    int busy; // 1 while the thread of this watcher runs

    public void Start()
    {
        lock (byName) { List<Watcher> l; if (!byName.TryGetValue(process, out l)) byName[process] = l = new List<Watcher>(); l.Add(this); }
        Wake(); // once, for a game that is open already
    }
    public static void Front(string processName)
    {
        if (string.IsNullOrEmpty(processName)) return;
        Watcher[] found = null;
        lock (byName) { List<Watcher> l; if (byName.TryGetValue(processName, out l)) found = l.ToArray(); }
        if (found != null) foreach (var w in found) w.Wake();
    }
    void Wake() { if (Interlocked.CompareExchange(ref busy, 1, 0) == 0) new Thread(Run) { IsBackground = true }.Start(); }

    protected void Set(AutoState s) { if (s == state) return; state = s; var e = StateChanged; if (e != null) e(s); }
    protected void Death() { var e = Died; if (e != null) e(); }
    protected abstract void Watch(Process game); // returns when the game closes

    void Run()
    {
        try
        {
            while (true)
            {
                Process game = null;
                foreach (var p in Process.GetProcessesByName(process)) { if (game == null) game = p; else p.Dispose(); }
                if (game == null) { Set(AutoState.NoGame); return; }
                using (game)
                {
                    string file = FileOf(game);
                    var e = Opened;
                    if (file != null && e != null) e(file);
                    try { Watch(game); }
                    catch (Win32Exception) { if (Alive(game)) { Set(AutoState.Failed); return; } } // for example, the game runs as administrator
                    catch (InvalidOperationException) { } // the game closed
                }
                Thread.Sleep(1000); // a launcher can start the game again at once
            }
        }
        finally { Interlocked.Exchange(ref busy, 0); }
    }
    static string FileOf(Process p) { try { return p.MainModule.FileName; } catch (Win32Exception) { return null; } catch (InvalidOperationException) { return null; } }
    static bool Alive(Process p) { try { return !p.HasExited; } catch (Win32Exception) { return true; } catch (InvalidOperationException) { return false; } }

}

// Undertale keeps its own number of deaths in undertale.ini: [General] Gameover="8.000000". It goes up at each game over.
public class UndertaleWatcher : Watcher
{
    public UndertaleWatcher() : base("UNDERTALE") { }
    static readonly string ini = Path.Combine(Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? "", "UNDERTALE", "undertale.ini");

    protected override void Watch(Process game)
    {
        int known = -1, before = -1;
        var failing = Stopwatch.StartNew();
        while (!game.HasExited)
        {
            int now = Read();
            if (now >= 0)
            {
                // The game writes the whole file again, so a number is real only when two reads in a row agree.
                if (now == before)
                {
                    // Only one more is a death. Another change is a reset or a different save file.
                    if (known >= 0 && now == known + 1) Death();
                    known = now;
                    Set(AutoState.Counting);
                }
                failing.Restart();
            }
            else if (failing.Elapsed.TotalSeconds > 10) Set(AutoState.Failed);
            before = now;
            Thread.Sleep(150);
        }
    }
    // -1 when the file is not readable now; 0 when the player has no death yet
    static int Read()
    {
        try
        {
            if (!File.Exists(ini)) return 0;
            using (var f = new FileStream(ini, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var r = new StreamReader(f))
            {
                bool general = false;
                for (string l = r.ReadLine(); l != null; l = r.ReadLine())
                {
                    l = l.Trim();
                    if (l.StartsWith("[")) general = l.Equals("[General]", StringComparison.OrdinalIgnoreCase);
                    else if (general && l.StartsWith("Gameover=", StringComparison.OrdinalIgnoreCase))
                    {
                        double v;
                        return double.TryParse(l.Substring(9).Trim('"', ' '), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v >= 0 && v < 1e9 ? (int)v : -1;
                    }
                }
                return 0;
            }
        }
        catch (IOException) { return -1; }
        catch (UnauthorizedAccessException) { return -1; }
    }
}

// Celeste writes the number of deaths of each save slot in Saves\<slot>.celeste next to the game: <TotalDeaths>8</TotalDeaths>.
// It saves at some moments only, so a few deaths can come together, a little late.
public class CelesteWatcher : Watcher
{
    public CelesteWatcher() : base("Celeste") { }
    class Slot { public DateTime At; public int Known = -1, Before = -1; }

    protected override void Watch(Process game)
    {
        string dir = Path.Combine(Path.GetDirectoryName(game.MainModule.FileName), "Saves");
        var slots = new Dictionary<string, Slot>(StringComparer.OrdinalIgnoreCase);
        bool first = true;
        Set(AutoState.Counting);
        while (!game.HasExited)
        {
            string[] files = new string[0];
            try { if (Directory.Exists(dir)) files = Directory.GetFiles(dir, "*.celeste"); }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
            foreach (string f in files)
            {
                int no;
                if (!int.TryParse(Path.GetFileNameWithoutExtension(f), NumberStyles.None, CultureInfo.InvariantCulture, out no)) continue; // settings and debug files
                Slot s;
                if (!slots.TryGetValue(f, out s)) slots[f] = s = new Slot { Known = first ? -1 : 0 }; // a slot made while the game is open starts at 0
                DateTime at = File.GetLastWriteTimeUtc(f);
                if (at == s.At) continue;
                int now = Read(f);
                if (now < 0 || now != s.Before) { s.Before = now; continue; } // real only when two reads in a row agree
                int more = now - s.Known;
                if (s.Known >= 0 && more > 0 && more <= 500) for (int i = 0; i < more; i++) Death(); // more than that is another save put in its place
                s.Known = now; s.At = at;
            }
            first = false;
            Thread.Sleep(400);
        }
    }
    // -1 when the file is not whole now
    public static int Read(string file)
    {
        try
        {
            using (var f = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var r = new StreamReader(f))
            {
                string t = r.ReadToEnd(); int v;
                if (t.IndexOf("</SaveData>", StringComparison.Ordinal) < 0) return -1;
                var m = System.Text.RegularExpressions.Regex.Match(t, @"<TotalDeaths>(\d{1,8})</TotalDeaths>");
                return m.Success && int.TryParse(m.Groups[1].Value, out v) ? v : -1;
            }
        }
        catch (IOException) { return -1; }
        catch (UnauthorizedAccessException) { return -1; }
    }
}

// The box of a death screen, from game.json. X, Y, W, H are parts of the game window (0 to 1).
public class ScreenSpot
{
    public double X { get; set; }
    public double Y { get; set; }
    public double W { get; set; }
    public double H { get; set; }
    public double Red { get; set; }  // at least this part of the middle rows is the red of the words
    public double Dark { get; set; } // and at least this part of the middle rows is the dark band behind them
}

// Games with a clear death screen, such as the red "YOU DIED" of ELDEN RING. It only looks at the screen while the
// game is in front, and never opens the game itself, so anti-cheat has nothing to see.
public class ScreenWatcher : Watcher
{
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out int pid);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out Box r);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h, ref Spot p);
    struct Box { public int L, T, R, B; }
    struct Spot { public int X, Y; }

    readonly ScreenSpot spot;
    public ScreenWatcher(string process, ScreenSpot s) : base(process) { spot = s; }

    protected override void Watch(Process game)
    {
        int hits = 0, misses = 0;
        bool shown = false;
        Set(AutoState.Counting);
        while (!game.HasExited)
        {
            var b = Grab(game.Id);
            if (b != null)
                using (b)
                {
                    if (IsDeath(b, spot)) { hits++; misses = 0; } else { misses++; hits = 0; }
                    if (!shown && hits >= 3) { shown = true; Death(); } // about half a second, so one odd frame does not count
                    if (shown && misses >= 20) shown = false;           // the words are gone for 3 seconds: ready for the next death
                }
            Thread.Sleep(150);
        }
    }

    // The box of the game window, or null when the game is not in front
    System.Drawing.Bitmap Grab(int pid)
    {
        IntPtr w = GetForegroundWindow();
        int owner;
        if (w == IntPtr.Zero || IsIconic(w)) return null;
        GetWindowThreadProcessId(w, out owner);
        Box c; var at = new Spot();
        if (owner != pid || !GetClientRect(w, out c) || !ClientToScreen(w, ref at) || c.R < 64 || c.B < 64) return null;
        int width = Math.Max(8, (int)(c.R * spot.W)), height = Math.Max(8, (int)(c.B * spot.H));
        var b = new System.Drawing.Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
        try { using (var g = System.Drawing.Graphics.FromImage(b)) g.CopyFromScreen(at.X + (int)(c.R * spot.X), at.Y + (int)(c.B * spot.Y), 0, 0, b.Size); }
        catch (Win32Exception) { b.Dispose(); return null; } // for example, the screen is locked
        return b;
    }

    // Red words in the middle rows, no red at the top and bottom rows, and a dark band. A red place in the game
    // (a red sky) has red in every row, so it does not count.
    public static bool IsDeath(System.Drawing.Bitmap b, ScreenSpot s)
    {
        var d = b.LockBits(new System.Drawing.Rectangle(0, 0, b.Width, b.Height), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
        var px = new byte[d.Stride * b.Height];
        Marshal.Copy(d.Scan0, px, 0, px.Length);
        b.UnlockBits(d);
        int all = 0, dark = 0, mid = 0, midRed = 0, edge = 0, edgeRed = 0;
        for (int y = 0; y < b.Height; y += 2)
        {
            bool middle = y >= b.Height / 4 && y < b.Height * 3 / 4, outer = y < b.Height / 5 || y >= b.Height * 4 / 5;
            for (int x = 0; x < b.Width; x += 2)
            {
                int o = y * d.Stride + x * 4, B = px[o], G = px[o + 1], R = px[o + 2];
                bool red = R >= 80 && R > G * 2 && R > B * 2;
                all++;
                if (middle) { mid++; if (red) midRed++; else if (R < 50 && G < 50 && B < 50) dark++; }
                if (outer) { edge++; if (red) edgeRed++; }
            }
        }
        if (all == 0 || mid == 0 || edge == 0) return false;
        double words = (double)midRed / mid;
        return words >= s.Red && words <= 0.6 && (double)edgeRed / edge <= 0.01 && (double)dark / mid >= s.Dark;
    }
}

// Hollow Knight and Silksong: the same class of the same maker.
public class HeroWatcher : Watcher
{
    readonly bool search; // try both layouts of Mono, and count only with the one that proves right
    public HeroWatcher(string process, bool layouts) : base(process) { search = layouts; }

    protected override void Watch(Process game)
    {
        using (var m = new MonoReader(game.Id))
        {
            if (state != AutoState.Failed) Set(AutoState.Linking);
            var since = Stopwatch.StartNew();
            long image = 0, hero = 0, statics = 0;
            int instance = 0, states = 0, dead = -1, last = -1, classes = MonoReader.ClassesAt[0], methods = 0;
            bool proved = !search;
            while (!game.HasExited)
            {
                if (dead < 0) // still looking; the classes appear while the game starts and when a save is opened
                {
                    if (image == 0)
                    {
                        long mod = MonoModule(game);
                        if (mod != 0) image = m.FindImage(mod, "Assembly-CSharp");
                        if (image == 0 && since.Elapsed.TotalSeconds > 90) Set(AutoState.Failed);
                    }
                    if (image != 0)
                    {
                        foreach (int c in search ? MonoReader.ClassesAt : new[] { classes })
                            if (hero == 0 && (hero = m.FindClass(image, "HeroController", c)) != 0) classes = c;
                        if (hero != 0) statics = m.Statics(hero, MonoReader.MethodsAt[0]);
                        long st = statics == 0 ? 0 : m.FindClass(image, "HeroControllerStates", classes);
                        if (st != 0)
                        {
                            instance = m.Offset(hero, "_instance"); states = m.Offset(hero, "cState"); dead = m.Offset(st, "dead");
                            if (instance < 0 || states < 0 || dead < 0) { dead = -1; Set(AutoState.Failed); }
                        }
                    }
                    if (dead < 0) { Thread.Sleep(1000); continue; }
                }
                if (!proved) // the object must say that it is a HeroController, or this is not the place
                {
                    statics = m.Statics(hero, MonoReader.MethodsAt[methods]);
                    long o = m.Ptr(statics + instance);
                    if (o != 0 && m.Ptr(m.Ptr(o)) == hero) proved = true;
                    else { methods = 1 - methods; Set(AutoState.Linking); Thread.Sleep(500); continue; }
                }
                long h = m.Ptr(statics + instance), s = h == 0 ? 0 : m.Ptr(h + states);
                int now = s == 0 ? -1 : m.Byte(s + dead);
                if (now != 0 && now != 1) now = -1; // no hero: main menu or loading
                // The game keeps "dead" on for seconds, until the hero stands up again. Only the change counts.
                if (last == 0 && now == 1) { Death(); }
                last = now;
                Set(now < 0 ? AutoState.Linking : AutoState.Counting);
                Thread.Sleep(100);
            }
        }
    }
    static long MonoModule(Process p)
    {
        p.Refresh();
        try
        {
            foreach (ProcessModule x in p.Modules)
                if (x.ModuleName.Equals("mono-2.0-bdwgc.dll", StringComparison.OrdinalIgnoreCase)) return x.BaseAddress.ToInt64();
        }
        catch (Win32Exception) { } // the list is not readable while the process starts
        return 0;
    }
}
