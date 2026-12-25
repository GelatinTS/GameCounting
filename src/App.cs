// Death Count: small WPF app. Built with the C# 5 compiler that ships with Windows (see build.ps1).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

[assembly: AssemblyTitle("Game Counting")]
[assembly: AssemblyVersion("0.26.2.0")] // the general settings show the first three numbers; how to count it: CHANGELOG.md
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]

// Every text of the program, in Thai and English. Texts with a key are for the XAML files ({DynamicResource tBack}).
public static class Words
{
    public static bool En;
    public static string Of(string th, string en) { return En ? en : th; }
    public static void Apply(ResourceDictionary r) { for (int i = 0; i < table.Length; i += 3) r[table[i]] = table[i + (En ? 2 : 1)]; }
    static readonly string[] table =
    {
        "tDeaths", "จำนวนครั้งที่ตาย", "Number of deaths",
        "tTypeCount", "คลิกเพื่อพิมพ์ยอดเอง", "Click to type the number",
        "tAdd", "เพิ่ม 1", "Add 1",
        "tRemove", "ลด 1", "Remove 1",
        "tPickGame", "เลือกเกม", "Choose a game",
        "tSearch", "ค้นหาเกม", "Search games",
        "tClear", "ล้างคำค้น", "Clear the search",
        "tNew", "สร้างเกมใหม่", "New game",
        "tClearAll", "เลิกโหลดทุกเกม", "Remove all downloads",
        "tNoMatch", "ไม่มีเกมชื่อนี้", "No game with this name",
        "tName", "ชื่อเกม", "Game name",
        "tColor", "สีประจำเกม", "Game colour",
        "tDelete", "ลบเกม", "Delete",
        "tGeneral", "ทั่วไป", "General",
        "tBanner", "แบนเนอร์", "Banner",
        "tKeys", "ปุ่มลัด", "Hotkeys",
        "tOnScreen", "แสดงแบนเนอร์บนจอเกม", "Show banner over the game",
        "tLang", "ภาษา", "Language",
        "tStream", "สตรีม", "Stream",
        "tPin", "ปักไว้มุมขวาล่าง", "Pin to bottom right",
        "tOnOpen", "เมื่อเปิดเกม", "On game launch",
        "tOff", "ปิด", "Off",
        "tAskFirst", "ถามก่อน", "Ask first",
        "tJustCount", "นับทันที", "Always",
        "tGroupPref", "การใช้งาน", "PREFERENCES",
        "tGroupAuto", "นับอัตโนมัติ", "AUTO COUNT",
        "tGroupAbout", "เกี่ยวกับ", "ABOUT",
        "tGroupScreen", "บนจอเกม", "ON SCREEN",
        "tGroupObs", "OBS", "OBS",
        "tMadeBy", "สร้างโดย", "Made by",
        "tObsHint", "ใน OBS: เพิ่ม Browser source แล้ววางลิงก์นี้", "In OBS: add a Browser source, paste the link.",
        "tObs", "ลิงก์ OBS", "OBS link",
        "tCopy", "คัดลอก", "Copy",
        "tCopyObs", "คัดลอกลิงก์ OBS", "Copy the OBS link",
        "tObsSize", "ขนาดใน OBS", "Size in OBS",
        "tVersion", "เวอร์ชัน", "Version",
        "tStyle", "รูปแบบแบนเนอร์", "Banner style",
        "tStyleA", "แบบ A", "Style A",
        "tStyleB", "แบบ B", "Style B",
        "tSize", "ขนาดแบนเนอร์", "Banner size",
        "tSizeNote", "ใส่ได้ 50 ถึง 200", "Use 50 to 200",
        "tSizeType", "พิมพ์ขนาดแบนเนอร์เป็นเปอร์เซ็นต์", "Type the banner size in percent",
        "tShowName", "แสดงชื่อเกมบนแบนเนอร์", "Show game name on banner",
        "tShowTotal", "แสดงจำนวนตายทั้งหมดบนแบนเนอร์", "Show total deaths on banner",
        "tShowToday", "แสดงจำนวนตายวันนี้บนแบนเนอร์", "Show today's deaths on banner",
        "tShowArt", "แสดงรูปบนแบนเนอร์", "Show picture on banner",
        "tParts", "สิ่งที่แสดงบนแบนเนอร์", "Show on the banner",
        "tPartName", "ชื่อเกม", "Name",
        "tPartTotal", "ตายทั้งหมด", "Total",
        "tPartToday", "วันนี้", "Today",
        "tPartArt", "รูป", "Picture", "tCharacters", "ตัวละครในธีม Cuphead", "Cuphead characters",
        "tFade", "ความทึบแบนเนอร์", "Banner opacity",
        "tFadeTip", "ตัวเลขการตายไม่จางตาม", "The death numbers stay solid",
        "tFadeType", "พิมพ์ความทึบแบนเนอร์เป็นเปอร์เซ็นต์", "Type the banner opacity in percent",
        "tKeyAdd", "เพิ่มจำนวนตาย 1 ครั้ง", "Add 1 death",
        "tKeyRemove", "ลดจำนวนตาย 1 ครั้ง", "Remove 1 death",
        "tKeyBanner", "ซ่อนหรือแสดงแบนเนอร์บนจอเกม", "Show or hide the banner",
        "tKeyHelp", "คลิกช่อง แล้วกดปุ่มที่อยากใช้", "Click a box, then press the key you want",
        "tClose", "ปิดโปรแกรม", "Close",
        "tMin", "ย่อ", "Minimize",
        "tSettings", "ตั้งค่า", "Settings",
        "tEdit", "แก้ไขเกม", "Edit game",
        "tEditTip", "แก้ไขชื่อ สี หรือลบเกม", "Change the name or colour, or delete the game",
        "tBack", "กลับ", "Back",
        "tHome", "เลือกเกมที่จะนับ", "Choose a game to count",
        "tStart", "เลือกสิ่งที่จะนับ", "Choose what to count",
        "tSoon", "เร็วๆ นี้", "Coming soon",
        "tRemoveDeath", "เอาออกจาก Death Count", "Remove from Death Count",
        "tKindsLayout","การจัดหน้าระบบการนับ", "Counting kinds layout",
        "tRow", "แนวนอน", "Side by side",
        "tColumn", "แนวตั้ง", "One under another",
                };
}

public class Game
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Nick { get; set; } // the user's own name for a built-in game
    public string Color { get; set; }
    public int Total { get; set; }
    public Dictionary<string, int> Days { get; set; }
    public List<string> Counters { get; set; } // what this game counts: "death" now, more kinds later. A DLC uses the list of its game.
    public Game() { Id = Guid.NewGuid().ToString("N"); Name = ""; Days = new Dictionary<string, int>(); Counters = new List<string>(); }

    [ScriptIgnore]
    public bool Auto { get { return Store.BuiltIn.ContainsKey(Id); } } // a built-in game: from games\<id>\game.json
    [ScriptIgnore]
    public string Base { get { string o; return GameInfo.Owner.TryGetValue(Id, out o) ? o : Id; } } // a DLC plays in its game: same look, icon and counting
    [ScriptIgnore]
    public bool IsDlc { get { return GameInfo.Owner.ContainsKey(Id); } }
    [ScriptIgnore]
    public string Released { get { var d = GameInfo.DlcOf(Id); var i = GameInfo.Of(Id); return d != null ? d.Released ?? "" : i != null ? i.Released ?? "" : ""; } }
    [ScriptIgnore]
    public bool Self { get { var i = GameInfo.Of(Base); return i != null && (i.Count == "memory" || i.Count == "save-file" || i.Count == "screen" && i.Screen != null); } } // counts by itself; the others use +1
    [ScriptIgnore]
    public string Look { get { return IsDlc && Heads.For(this) ? Heads.Snow : Store.Themed.Contains(Base) ? Base : "plain"; } }
    public static string DayKey { get { return DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); } }
    public int TodayCount() { int v; return Days.TryGetValue(DayKey, out v) ? v : 0; }
    public bool Add(int d)
    {
        int next = Total + d;
        if (next < 0 || next > Store.Max) return false;
        Total = next;
        Days[DayKey] = Math.Max(0, TodayCount() + d);
        return true;
    }
}

public class HotKey
{
    public int Mod { get; set; }
    public int Vk { get; set; }
    public override string ToString()
    {
        var p = new List<string>();
        if ((Mod & 2) != 0) p.Add("Ctrl");
        if ((Mod & 1) != 0) p.Add("Alt");
        if ((Mod & 4) != 0) p.Add("Shift");
        p.Add(Vk == 0x6B ? "Numpad +" : Vk == 0x6D ? "Numpad −" : KeyInterop.KeyFromVirtualKey(Vk).ToString());
        return string.Join(" + ", p);
    }
}

public class Store
{
    public const int Max = 99999;
    public const string SilksongId = "silksong", UndertaleId = "undertale", EldenId = "eldenring";
    public static readonly string[] Themed = new[] { SilksongId, UndertaleId, EldenId }.Concat(global::Look.Ids).ToArray(); // games with their own theme; the others look plain until theirs is ready
    // A built-in game shows its name as the logo of the game (copied from Steam, see GameArt), unless the user gave it a name of their own
    public static bool HasLogo(Game g) { return LogoOf(g) != ""; }
    public static string LogoOf(Game g) { return Themed.Contains(g.Base) && string.IsNullOrWhiteSpace(g.Nick) && !(global::Look.Of(g.Base) != null && global::Look.Of(g.Base).noLogo) && GameArt.Logo(g.Base) != null ? g.Base : ""; }
    public static readonly Dictionary<string, string> BuiltIn = GameInfo.All.SelectMany(g => new[] { new KeyValuePair<string, string>(g.Id, g.Name) }.Concat(g.Dlc.Select(d => new KeyValuePair<string, string>(d.Id, d.Name))))
        .ToDictionary(p => p.Key, p => p.Value); // from games\<id>\game.json, with the DLC of each game
    public static readonly string[] Sorts = { "az", "za", "most", "least", "new", "old" };
    public int Version { get; set; } // of the data file; files from before version 3 have none
    public List<Game> Games { get; set; }
    public string CurrentId { get; set; }
    public HotKey[] Keys { get; set; }
    public bool OverlayOn { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Scale { get; set; }
    // the window of the program
    public bool Locked { get; set; } // stays at the bottom right of its screen
    public string Screen { get; set; } // the name that Windows gives to the screen; empty: the one with the mouse
    public double? WinX { get; set; } // the place that the user chose while it was not locked
    public double? WinY { get; set; }
    public Dictionary<string, string> Seen { get; set; } // the program file of each supported game that was open once
    public int Port { get; set; }
    // the banner, and the language of the whole program
    public bool ShowName { get; set; }
    public bool ShowTotal { get; set; }
    public bool ShowToday { get; set; }
    public bool ShowArt { get; set; }
    public bool Characters { get; set; } // the heads in the Cuphead theme (Heads.cs)
    public double BannerOpacity { get; set; } // 0 to 1: the box and its pictures; the numbers stay solid
    public string Lang { get; set; }
    public string Style { get; set; } // A: today is under the total, B: today is beside it
    // counting by itself
    public bool AutoOn { get; set; }
    public bool AutoAsk { get; set; } // ask each time a game opens
    public string Sort { get; set; } // the order of the list: az, za, most, least deaths, new (the date the game came out)
    public string KindsLayout { get; set; } // the boxes of the start page: row (side by side) or column (one under the other)
    public List<string> Packs { get; set; } // the built-in games whose pack (theme) is downloaded; a game needs its pack before anything else

    public Store()
    {
        Games = new List<Game>(); Seen = new Dictionary<string, string>();
        Keys = DefaultKeys();
        OverlayOn = true; X = 24; Y = 24; Scale = 1; Port = 8777; BannerOpacity = 1;
        ShowName = ShowTotal = ShowToday = ShowArt = Characters = true; Lang = "th"; Style = "A"; Locked = true; Screen = ""; AutoOn = AutoAsk = true; KindsLayout = "row";
    }
    static HotKey[] DefaultKeys()
    {
        // + and - of the number pad, F9. The main + and - keys also type Thai letters, so they work only inside the window.
        return new[] { new HotKey { Vk = 0x6B }, new HotKey { Vk = 0x6D }, new HotKey { Vk = 0x78 } };
    }
    [ScriptIgnore]
    public Game Current { get { return Games.First(g => g.Id == CurrentId); } }
    public Game Find(string id) { return Games.First(g => g.Id == id); }

    public static readonly string Dir = Environment.GetEnvironmentVariable("GAMECOUNTING_DIR")
        ?? Environment.GetEnvironmentVariable("DEATHCOUNT_DIR")
        ?? MoveOldFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GameCounting"));

    // the program used to be called Death Count and kept its data in %APPDATA%\DeathCount:
    // the first time, copy that folder over (the old one stays as it was, as a backup)
    static string MoveOldFolder(string dir)
    {
        string old = Path.Combine(Path.GetDirectoryName(dir), "DeathCount");
        try
        {
            if (!Directory.Exists(dir) && File.Exists(Path.Combine(old, "data.json")))
            {
                string tmp = dir + ".copying";
                if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
                foreach (string d in Directory.GetDirectories(old, "*", SearchOption.AllDirectories))
                    Directory.CreateDirectory(tmp + d.Substring(old.Length));
                Directory.CreateDirectory(tmp);
                foreach (string f in Directory.GetFiles(old, "*", SearchOption.AllDirectories))
                    File.Copy(f, tmp + f.Substring(old.Length));
                Directory.Move(tmp, dir); // only a full copy gets the new name
            }
        }
        catch { }
        return dir;
    }
    static string FilePath { get { return Path.Combine(Dir, "data.json"); } }

    void Normalize()
    {
        if (Lang != "en") Lang = "th";
        if (Screen == null) Screen = "";
        if (Seen == null) Seen = new Dictionary<string, string>();
        Words.En = Lang == "en";
        if (Games == null) Games = new List<Game>();
        Games.RemoveAll(g => g == null || string.IsNullOrEmpty(g.Id));
        if (!Games.Any(g => g.Id == SilksongId))
        {
            Games.Insert(0, new Game { Id = SilksongId });
            // version 1 made this empty game because it had no built-in game
            Games.RemoveAll(g => g.Name == "เกมแรกของฉัน" && g.Total == 0 && (g.Days == null || g.Days.Count == 0));
        }
        if (!Games.Any(g => g.Id == UndertaleId)) Games.Insert(1, new Game { Id = UndertaleId });
        foreach (string id in BuiltIn.Keys) if (!Games.Any(g => g.Id == id)) Games.Add(new Game { Id = id }); // a game added in a later version
        foreach (var b in BuiltIn) { var g = Find(b.Key); g.Name = string.IsNullOrWhiteSpace(g.Nick) ? b.Value : g.Nick; }
        foreach (var g in Games)
        {
            if (g.Days == null) g.Days = new Dictionary<string, int>();
            if (string.IsNullOrWhiteSpace(g.Name)) g.Name = Words.Of("ไม่มีชื่อ", "No name");
            if (!Theme.Colors.Contains(g.Color)) g.Color = Theme.Colors[0];
            g.Total = Math.Max(0, Math.Min(Max, g.Total));
        }
        if (!Games.Any(g => g.Id == CurrentId)) CurrentId = SilksongId;
        if (Keys == null || Keys.Length != 3 || Keys.Any(k => k == null || k.Vk == 0)) Keys = DefaultKeys();
        if (Version < 3 && Keys[0].Vk == 0x77 && Keys[1].Vk == 0x76 && Keys.All(k => k.Mod == 0)) // the old default F8 and F7
        {
            var d = DefaultKeys();
            Keys[0] = d[0]; Keys[1] = d[1];
        }
        foreach (var g in Games) if (g.Counters == null) g.Counters = new List<string>();
        if (KindsLayout != "column") KindsLayout = "row";
        if (Version < 5) // before version 5 every game counted deaths: keep the ones that were used, and the user's own games
            foreach (var g in Games.Where(x => !x.IsDlc))
            {
                var id = g.Id;
                if (!g.Auto || Games.Any(x => x.Base == id && (x.Total > 0 || x.Days.Count > 0 || x.Id == CurrentId))) g.Counters.Add("death");
            }
        if (Version < 6 || Packs == null) Packs = new List<string>(); // version 6 brought packs: every game is downloaded again (the counts stay)
        Packs = Packs.Where(p => BuiltIn.ContainsKey(p)).Distinct().ToList();
        Version = 6;
        if (Style != "B") Style = "A";
        if (!Sorts.Contains(Sort)) Sort = "az";
        if (!(Scale >= 0.5 && Scale <= 2)) Scale = 1;
        if (!(BannerOpacity >= 0 && BannerOpacity <= 1)) BannerOpacity = 1;
        if (Port < 1024 || Port > 65000) Port = 8777;
    }

    // notice is set when a file was unreadable. The unreadable file is kept, never overwritten.
    public static Store Load(out string notice)
    {
        string kept = null;
        Store s = null;
        foreach (var path in new[] { FilePath, FilePath + ".bak" })
        {
            if (!File.Exists(path)) continue;
            try { s = new JavaScriptSerializer().Deserialize<Store>(File.ReadAllText(path, Encoding.UTF8)); }
            catch (ArgumentException) { }
            catch (InvalidOperationException) { }
            if (s != null) break;
            kept = path + ".bad-" + DateTime.Now.Ticks;
            File.Move(path, kept);
        }
        bool rescued = s != null;
        if (s == null) s = new Store();
        s.Normalize();
        notice = kept == null ? null : rescued ? Words.Of("ไฟล์ข้อมูลเสีย กู้จากไฟล์สำรองแล้ว ยอดอาจขาดไปเล็กน้อย", "The data file was damaged. Your counts came back from the backup, the last few deaths can be missing.")
            : Words.Of("ไฟล์ข้อมูลเสีย เก็บไฟล์เดิมไว้ที่ ", "The data file was damaged. The old file is kept at ") + kept;
        return s;
    }

    // The language of the saved data, for a message before the data is open.
    public static void ReadLanguage()
    {
        try { Words.En = File.Exists(FilePath) && File.ReadAllText(FilePath, Encoding.UTF8).Contains("\"Lang\":\"en\""); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    public void Save()
    {
        Directory.CreateDirectory(Dir);
        string tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, new JavaScriptSerializer().Serialize(this), new UTF8Encoding(false));
        for (int left = 10; ; left--) // another program, such as a virus scanner, can hold the file for a moment
        {
            try { if (File.Exists(FilePath)) File.Replace(tmp, FilePath, FilePath + ".bak"); else File.Move(tmp, FilePath); return; }
            catch (IOException) { if (left == 0 || !File.Exists(tmp)) throw; }
            catch (UnauthorizedAccessException) { if (left == 0) throw; }
            Thread.Sleep(20);
        }
    }
}

// Read-only page for OBS. It answers only on this computer.
public class ObsServer
{
    HttpListener listener;
    readonly Dictionary<string, byte[]> files;
    volatile string state = "{}";
    public string State { set { state = value; } }
    public int Port { get; private set; }

    public ObsServer(Dictionary<string, byte[]> f) { files = f; }

    public bool Start(int first)
    {
        for (int p = first; p < first + 10; p++)
        {
            var l = new HttpListener();
            l.Prefixes.Add("http://localhost:" + p + "/");
            try { l.Start(); } catch (HttpListenerException) { l.Close(); continue; }
            listener = l; Port = p;
            new Thread(Loop) { IsBackground = true }.Start();
            return true;
        }
        return false;
    }

    void Loop()
    {
        while (listener.IsListening)
        {
            try
            {
                var c = listener.GetContext();
                string path = c.Request.Url.AbsolutePath;
                byte[] body;
                if (path == "/state") body = Encoding.UTF8.GetBytes(state); else lock (files) if (!files.TryGetValue(path, out body)) body = new byte[0];
                if (body.Length == 0) c.Response.StatusCode = 404;
                c.Response.ContentType = path == "/state" ? "application/json; charset=utf-8" : path == "/" ? "text/html; charset=utf-8" : path.EndsWith(".png") ? "image/png" : "font/ttf";
                c.Response.Headers["Cache-Control"] = "no-store";
                c.Response.Close(body, false);
            }
            catch (HttpListenerException) { } // the client closed the connection
            catch (ObjectDisposedException) { return; }
            catch (InvalidOperationException) { }
        }
    }
    public void Stop() { if (listener != null) listener.Close(); }
}

// The look of a game. To support a new game: add games\<id>\game.json, a theme here, its art in Art.xaml, Banner.xaml
// and overlay.html, and a watcher in AutoCount.cs. Its logo and icon come from Steam (GameArt).
public static class Theme
{
    public static readonly string[] Colors = { "#F0B429", "#E4572E", "#D65A94", "#8E78E6", "#4A9FE0", "#59B98C" };
    static readonly string pack = System.IO.Packaging.PackUriHelper.UriSchemePack; // reading this first makes pack:// addresses valid
    static FontFamily Font(string names) { return new FontFamily(new Uri(pack + "://application:,,,/"), names); }
    static readonly FontFamily Plain = Font("./fonts/#Anuphan"), Serif = Font("./fonts/#Trirong"), Caps = Font("./fonts/#Cinzel, ./fonts/#Trirong"), Dots = Font("./fonts/#Death Dots, ./fonts/#Anuphan"),
        Terminal = Font("./fonts/#VT323, ./fonts/#Anuphan");

    public static Brush Brush(string hex) { var b = (Brush)new BrushConverter().ConvertFromString(hex); b.Freeze(); return b; }
    static void Set(ResourceDictionary r, params string[] kv) { for (int i = 0; i < kv.Length; i += 2) r[kv[i]] = Brush(kv[i + 1]); }

    public static void Apply(ResourceDictionary r, string look, string color)
    {
        r["Radius"] = new CornerRadius(5); r["EdgeW"] = new Thickness(0); r["BigSize"] = 18.0;
        r["NumWeight"] = FontWeights.Bold; r["TitleWeight"] = FontWeights.SemiBold;
        r["BannerText"] = 13.5; r["NoticeEdgeW"] = new Thickness(1); r["SmallNumFont"] = Plain; r["LineSize"] = 14.0; r["TitleSize"] = 15.0;
        var scene = Look.Of(look);
        if (scene != null) scene.Apply(r, Font); // the 8 newer games: Scene.cs
        else if (look == Store.SilksongId)
        {
            Set(r, "Deep", "#061319", "Line", "#3F6069", "Text", "#F3F6F4", "Dim", "#B4C9CD", "Acc", "#C8202F", "Btn", "#1B4350", "Edge", "#5F0C16",
                "Main", "#5F0C16", "MainText", "#FFFFFF", "Second", "#5F0C16", "SecondText", "#FFFFFF", "Rim", "#6F929B",
                "BannerHead", "#99061319", "BannerFoot", "#00000000", "BannerDim", "#D5E5E7", "BannerLine", "#66F3F6F4", "NoticeEdge", "#3F6069", "NoticeYes", "#C8202F", "NoticeNo", "#1B4350", "NoticeNoText", "#F3F6F4");
            var bg = new RadialGradientBrush { Center = new Point(0.62, 0.34), GradientOrigin = new Point(0.62, 0.34), RadiusX = 0.8, RadiusY = 0.75 };
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x1F, 0x5C, 0x6B), 0));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x10, 0x36, 0x42), 0.42));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x07, 0x1A, 0x22), 1));
            bg.Freeze();
            r["Bg"] = bg;
            r["UiFont"] = r["BigFont"] = r["LineFont"] = Serif; r["NumFont"] = r["TitleFont"] = r["SmallNumFont"] = Caps;
            r["TitleWeight"] = FontWeights.Bold;
        }
        else if (look == Store.UndertaleId)
        {
            Set(r, "Bg", "#000000", "Deep", "#17121D", "Line", "#6A6A6A", "Text", "#FFFFFF", "Dim", "#A3A3A3", "Acc", "#E00000", "Btn", "#303030", "Edge", "#FFFFFF",
                "Main", "#000000", "MainText", "#FFFFFF", "Second", "#000000", "SecondText", "#FFFFFF", "Rim", "#8C8C8C",
                "BannerHead", "#00000000", "BannerFoot", "#00000000", "BannerDim", "#FFFFFF", "BannerLine", "#FFFFFF", "NoticeEdge", "#FFFFFF", "NoticeYes", "#000000", "NoticeNo", "#000000", "NoticeNoText", "#FFFFFF");
            r["UiFont"] = r["LineFont"] = Plain; r["BigFont"] = r["TitleFont"] = r["SmallNumFont"] = Terminal; r["NumFont"] = Dots; r["TitleSize"] = 24.0;
            r["Radius"] = new CornerRadius(0); r["EdgeW"] = new Thickness(3); r["BigSize"] = 36.0; r["BannerText"] = 21.0; r["NoticeEdgeW"] = new Thickness(4);
            r["NumWeight"] = r["TitleWeight"] = FontWeights.Normal; // the pixel fonts have one weight
        }
        else if (look == Store.EldenId) // "Grace light" by Art: gold light from below, a thin stone-gold frame
        {
            Set(r, "Deep", "#0E0F11", "Line", "#8C7443", "Text", "#F1EAD8", "Dim", "#CDB987", "Acc", "#E8C977", "Btn", "#22201B", "Edge", "#8C7443",
                "Main", "#22201B", "MainText", "#ECD9A2", "Second", "#22201B", "SecondText", "#ECD9A2", "Rim", "#8C7443",
                "BannerHead", "#B30E0F11", "BannerFoot", "#00000000", "BannerDim", "#CDB987", "BannerLine", "#B8914A", "NoticeEdge", "#8C7443", "NoticeYes", "#22201B", "NoticeNo", "#22201B", "NoticeNoText", "#ECD9A2");
            var bg = new RadialGradientBrush { Center = new Point(0.5, 0.98), GradientOrigin = new Point(0.5, 0.98), RadiusX = 0.75, RadiusY = 0.75 };
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x7A, 0x5A, 0x22), 0));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x2A, 0x24, 0x18), 0.35));
            bg.GradientStops.Add(new GradientStop(Color.FromRgb(0x14, 0x15, 0x17), 1));
            bg.Freeze();
            r["Bg"] = bg;
            r["UiFont"] = Plain; r["LineFont"] = Serif; r["BigFont"] = r["NumFont"] = r["TitleFont"] = r["SmallNumFont"] = Caps;
            r["TitleWeight"] = FontWeights.Bold; r["Radius"] = new CornerRadius(3); r["EdgeW"] = new Thickness(1.5); r["BigSize"] = 20.0;
        }
        else
        {
            Set(r, "Bg", "#22242B", "Deep", "#17181D", "Line", "#565B69", "Text", "#F3F6F4", "Dim", "#B0B3BD", "Acc", color, "Btn", "#343742", "Edge", "#343742",
                "Main", color, "MainText", "#17181D", "Second", "#343742", "SecondText", "#F3F6F4", "Rim", "#7A8092",
                "BannerHead", "#17181D", "BannerFoot", "#17181D", "BannerDim", "#C3C6CF", "BannerLine", "#66F3F6F4",
                "NoticeEdge", "#565B69", "NoticeYes", color, "NoticeNo", "#343742", "NoticeNoText", "#F3F6F4");
            r["UiFont"] = r["BigFont"] = r["NumFont"] = r["TitleFont"] = r["LineFont"] = Plain;
        }
    }
}

// What the automatic count does now: a small icon and a short text in the title bar. overlay.html draws the same path.
public class Status
{
    public string path { get; set; } // in a box of 12 x 12
    public string color { get; set; }
    public bool fill { get; set; }
    public string text { get; set; }
    const string ring = "M11,6 A5,5 0 1 1 11,5.99 ";
    public static Status Of(bool on, bool waits, AutoState s)
    {
        if (!on) return new Status { path = ring + "M2.6,2.6 L9.4,9.4", color = "#A9AEBA", text = Words.Of("ปิดออโต้", "Auto off") };
        if (waits) return new Status { path = "M3,1.5 L10.5,6 L3,10.5 Z", color = "#F0B429", fill = true, text = Words.Of("ยังไม่นับ", "Not counting") };
        if (s == AutoState.Counting) return new Status { path = "M10,6 A4,4 0 1 1 10,5.99 Z", color = "#7BE0A3", fill = true, text = Words.Of("กำลังนับ", "Counting") };
        if (s == AutoState.Linking) return new Status { path = ring + "M6,3.2 V6.2 L8,7.4", color = "#F0B429", text = Words.Of("รอเข้าเซฟ", "Open a save") };
        if (s == AutoState.Failed) return new Status { path = "M6,1.5 V7 M6,10 V10.2", color = "#FF7A6E", text = Words.Of("อ่านไม่ได้", "Cannot read") };
        return new Status { path = ring + "M6,3.2 V6.2 L8,7.4", color = "#C3C9D2", text = Words.Of("รอเปิดเกม", "Waiting") };
    }
    public void Draw(System.Windows.Shapes.Path icon, TextBlock label)
    {
        icon.Data = Geometry.Parse(path); icon.Stroke = Theme.Brush(color); icon.Fill = fill ? icon.Stroke : null;
        label.Text = text;
    }
}

// The banner from Banner.xaml. It is on the screen once, once as the preview in settings, and once for each game on the home page.
public class Banner
{
    public const double Width = 300, Height = 124; // the same for both styles
    public readonly Grid Root;
    public readonly Border Move;
    readonly SolidColorBrush ink = new SolidColorBrush(Color.FromRgb(0xF3, 0xF6, 0xF4));
    static readonly string[] Nums = { "NumA", "NumB" };

    public Banner(Stream xaml)
    {
        using (xaml) Root = (Grid)XamlReader.Load(xaml);
        Move = E<Border>("Move");
        foreach (string n in Nums) { E<TextBlock>(n).Foreground = ink; E<TextBlock>(n).RenderTransform = new ScaleTransform(1, 1); }
        art = new NumArt { Width = Width, Height = Height, RenderTransform = sceneScale };
        Root.Children.Insert(Root.Children.IndexOf(E<FrameworkElement>("SceneNums")), art);
        E<Grid>("Deco").Children.Add(heads);
    }
    readonly Canvas heads = new Canvas { IsHitTestVisible = false }; // the characters of the Cuphead theme
    readonly NumArt art; // the number of the games that draw it (Look.numArt), for both styles
    T E<T>(string n) where T : FrameworkElement { return (T)Root.FindName(n); }
    void Show(string n, bool on) { E<FrameworkElement>(n).Visibility = on ? Visibility.Visible : Visibility.Collapsed; }
    void PutArt(double x, double y, double w, double h) { var e = E<Grid>("Art"); e.Margin = new Thickness(x, y, 0, 0); e.Width = w; e.Height = h; }
    static string N(int v) { return v.ToString(CultureInfo.InvariantCulture); }
    public static string TodayWord() { return Words.Of("วันนี้", "Today"); }
    public const string NoGame = "none";
    // The plain banner for the time when no game is chosen. It has no numbers.
    public static Game Empty() { return new Game { Id = NoGame, Name = Words.Of("ยังไม่ได้เลือกเกม", "No game chosen"), Color = "#A9AEBA" }; }
    static string N(Game g, int v) { return g.Id == NoGame ? "–" : N(v); }
    public static string TotalText(Game g) { return N(g, g.Total); }
    public static string TodayNumber(Game g) { return N(g, g.TodayCount()); }
    public static string TodayText(Game g) { if (g.Id == NoGame) return TodayWord() + " –";  return TodayWord() + " " + N(g.TodayCount()) + Words.Of(" ครั้ง", ""); }

    // The box keeps its size for every number, name and choice of parts. overlay.html has the same places.
    public void Update(Store s, Game g, Status now) { Update(s, g, now, s.ShowName, s.ShowTotal, s.ShowToday, s.ShowArt); }
    public void Update(Store s, Game g, Status now, bool showName, bool showTotal, bool showToday, bool showArt)
    {
        bool b = s.Style == "B", silk = g.Base == Store.SilksongId, under = g.Base == Store.UndertaleId, er = g.Base == Store.EldenId, plain = g.Look == "plain";
        Theme.Apply(Root.Resources, g.Look, g.Color);
        Root.Height = Height;
        E<Grid>("Deco").Opacity = s.BannerOpacity; // the box and its pictures; the numbers are outside Deco
        Show("State", now != null);
        if (now != null) now.Draw(E<System.Windows.Shapes.Path>("StateIcon"), E<TextBlock>("StateText"));
        Root.Clip = new RectangleGeometry(new Rect(0, 0, Width, Height), 8, 8);
        Show("Silk", silk); Show("Panel", plain && showArt); Show("Art", showArt); Show("Foot", showName);
        Show("MaskArt", silk); Show("SkullArt", plain); Show("CrackArt", under); Show("StarArt", er); Show("Grace", er);
        if (silk) PutArt(20, 33, 44, 58);
        else if (er) PutArt(24, 37, 52, 52); // the ring, in the middle of the frame on the left
        else if (under) PutArt(31, 38, 51, 48); // 3 px a dot, like the card
        else PutArt(20, showName ? 38 : 50, 44, 48);
        double foot = plain && !showName ? 0 : 24;
        E<Border>("Panel").Margin = new Thickness(0, 24, 0, foot);
        double left = !showArt ? 12 : under ? 92 : 84;
        E<Grid>("Numbers").Margin = er ? new Thickness(left, 28, b ? 8 : 12, 4) // the middle of the frame, top to bottom
            : under && !b && showToday ? new Thickness(left, 30, 8, 16) // Undertale: lower, away from the top bar; the logo is on the left only
            : new Thickness(left, 24, under || b ? 8 : 12, silk ? (b ? 35 : 27) : foot);

        Show("StyleA", !b); Show("StyleB", b);
        double down = er ? 4 : silk ? (b ? 4 : 7) : under ? (!showToday ? -2 : b ? -9 : -3) : b || !showToday ? 4 : 0; // the digits sit high in the line of these fonts
        foreach (string n in Nums)
        {
            var t = E<TextBlock>(n);
            t.Text = TotalText(g);
            t.FontSize = er ? (t.Text.Length > 4 ? 35 : 44) : silk ? 42 : under ? (showToday ? (b ? 35 : 40) : 50) : 46;
            t.Margin = new Thickness(0, down, 0, -down);
            t.Height = t.LineHeight = silk || er ? 38 : under ? (!b && showToday ? 44 : 54) : 42; // room for the dashes under the digits
            Show(n, showTotal);
        }
        Show("Filigree", silk && showTotal && showToday);
        E<Viewbox>("Filigree").RenderTransform = new TranslateTransform(0, silk && !b ? 2 : 0); // Silksong: the number sits 3 px lower, the line follows it; the today line stays above the red
        Show("GraceLine", er && showTotal && showToday); Show("TodayA", showToday); Show("SideB", showToday);
        E<TextBlock>("TodayA").Text = TodayText(g);
        E<TextBlock>("TodayB").Text = TodayWord(); E<TextBlock>("SmallB").Text = TodayNumber(g); E<TextBlock>("SmallB").FontSize = under ? 24 : 18;
        var side = E<Border>("SideB"); // in the middle when it is alone
        side.Width = showTotal ? (under ? 56 : 62) : double.NaN;
        DockPanel.SetDock(side, showTotal ? Dock.Right : Dock.Top);
        side.BorderThickness = new Thickness(showTotal ? (under ? 2 : 1.5) : 0, 0, 0, 0);
        Show("DashA", under && showTotal && showToday); Show("DashB", under && showTotal);
        if (under && showTotal) side.BorderThickness = new Thickness(0); // the dashes are the line
        E<StackPanel>("SideText").Margin = new Thickness(under && showTotal ? 2 : 0, 0, 0, 0);
        bool logo = Store.HasLogo(g);
        E<TextBlock>("Name").Text = logo ? "" : g.Name; E<Image>("Logo").Source = GameArt.Logo(er ? Store.EldenId : Store.UndertaleId); E<Image>("Logo").Height = er ? 13 : 14;
        // Elden Ring has a frame: the name sits in its bottom left corner, inside the frame
        E<Image>("Logo").Margin = E<TextBlock>("Name").Margin = er ? new Thickness(24, 0, 12, 8) : new Thickness(12, 0, 12, 0);
        E<Image>("Logo").VerticalAlignment = E<TextBlock>("Name").VerticalAlignment = er ? VerticalAlignment.Bottom : VerticalAlignment.Center; E<Image>("BigLogo").Source = GameArt.Logo(Store.SilksongId); Show("Logo", logo && (under || er)); Show("BigLogo", logo && silk && showName);
        if (er && showName) // the ring stands over the middle of the game name (overlay.html does the same)
        {
            double nw;
            var src = E<Image>("Logo").Source;
            if (logo) nw = src != null && src.Height > 0 ? 13 * src.Width / src.Height : 0;
            else { var nt = E<TextBlock>("Name"); nt.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); nw = nt.DesiredSize.Width - 36; }
            PutArt(Math.Max(12, Math.Min(60, 24 + nw / 2 - 26)), 37, 52, 52);
        }
        Scene(g, b, showName, showTotal, showToday, showArt);
    }

    // The 8 newer games: the drawings of Art and the places from Scene.cs (overlay.html does the same with /state)
    void Scene(Game g, bool b, bool showName, bool showTotal, bool showToday, bool showArt)
    {
        var l = global::Look.Of(g.Look);
        bool on = l != null;
        global::Look.Put(E<ContentControl>("Scene"), "ban", l, on);
        global::Look.Put(E<ContentControl>("SceneArt"), "art", l, on && showArt);
        global::Look.Put(E<ContentControl>("SceneLine"), "line", l, on && !b && showToday && (showTotal || l.lineToday));
        bool logo = on && Store.HasLogo(g), mark = on && !logo && l.textMark && string.IsNullOrWhiteSpace(g.Nick);
        global::Look.Put(E<ContentControl>("SceneName"), "bname", l, showName && (logo || mark));
        var who = Heads.Banner(l, g, b ? "B" : "A", showName, showTotal, showToday, showArt);
        Heads.Put(heads, who);
        rest = on ? global::Look.C(l.ink) : Color.FromRgb(0xF3, 0xF6, 0xF4);
        ink.BeginAnimation(SolidColorBrush.ColorProperty, null); ink.Color = rest;
        var big = E<Image>("BigLogo");
        bool drawn = on && l.numArt;
        art.Visibility = drawn && showTotal ? Visibility.Visible : Visibility.Collapsed;
        E<TextBlock>("NumB").Opacity = drawn ? 0 : 1; // it keeps the place
        if (on && l.sideInk != null) E<TextBlock>("SmallB").Foreground = Theme.Brush(l.sideInk); else E<TextBlock>("SmallB").ClearValue(TextBlock.ForegroundProperty);
        Show("SceneNums", on && !b); Show("Numbers", !on || b);
        if (on) E<TextBlock>("Name").Foreground = Theme.Brush(l.today); else E<TextBlock>("Name").ClearValue(TextBlock.ForegroundProperty);
        if (!on)
        {
            big.ClearValue(FrameworkElement.WidthProperty); big.Height = 30; big.Margin = new Thickness(12, 0, 0, 3); big.Stretch = Stretch.Uniform;
            big.HorizontalAlignment = HorizontalAlignment.Left; big.VerticalAlignment = VerticalAlignment.Bottom;
            E<TextBlock>("NumB").Effect = null;
            return;
        }
        Show("Silk", false); Show("Grace", false); Show("Panel", false); Show("Art", false); Show("Logo", false);
        Show("Foot", showName && !logo && !mark); // a name the user typed, or a game with no logo yet
        Show("BigLogo", showName && logo);
        if (logo && who.Count > 0) global::Look.Fit(big, GameArt.Logo(g.Base), Heads.Logo[0], Heads.Logo[1], Heads.Logo[2], Heads.Logo[3], true, Height);
        else if (logo) global::Look.Fit(big, GameArt.Logo(g.Base), l.blx, l.blb, l.blw, l.blh, l.blmid, Height);
        Effect glow = l.glow == null ? null : new DropShadowEffect { Color = global::Look.C(l.glow), ShadowDepth = 0, BlurRadius = 12, Opacity = 0.9 };
        if (b) // style B: the box of style B, at the right of the picture
        {
            double start = l.art && showArt ? 104 : l.bleft > 0 && showName ? l.bleft : 12;
            E<Grid>("Numbers").Margin = new Thickness(start, 24, 8, 24);
            E<TextBlock>("NumB").Effect = drawn ? null : glow;
            if (drawn) { art.Effect = glow; art.Put(l, TotalText(g), (start + (showToday ? 230 : 292)) / 2, 62 + l.bs * 0.33, l.bs * 0.9, true, ink, E<TextBlock>("NumB").FontFamily); }
            return;
        }
        double cx = l.art && !showArt && !l.bfix ? 150 : l.bx;
        var num = E<TextBlock>("NumS");
        num.Text = TotalText(g); num.Foreground = ink; num.Effect = glow;
        num.FontSize = l.bs * (num.Text.Length > 4 ? 0.8 : 1);
        double bl, lh; global::Look.Line(num.FontFamily, num.FontWeight, num.FontSize, out bl, out lh);
        Canvas.SetLeft(num, cx - num.Width / 2); Canvas.SetTop(num, l.by - bl);
        var tg = new TransformGroup(); if (l.skew != 0) tg.Children.Add(new SkewTransform(l.skew, 0)); tg.Children.Add(sceneScale);
        num.RenderTransform = tg;
        num.Visibility = showTotal && !drawn ? Visibility.Visible : Visibility.Collapsed;
        if (drawn) { art.Effect = glow; art.Put(l, num.Text, cx, l.by, l.bs, true, ink, num.FontFamily); }
        var day = E<TextBlock>("TodayS");
        day.Text = TodayText(g); day.Foreground = Theme.Brush(l.today); day.FontWeight = l.TodayWeight; day.FontSize = l.btoday; day.Effect = global::Look.Hard(l.todayShadow, 1);
        double tb, th; global::Look.Line(day.FontFamily, day.FontWeight, day.FontSize, out tb, out th);
        Canvas.SetLeft(day, (l.skew != 0 ? cx - 4 : cx) - day.Width / 2); Canvas.SetTop(day, l.bty - tb);
        day.Visibility = showToday ? Visibility.Visible : Visibility.Collapsed;
    }
    Color rest = Color.FromRgb(0xF3, 0xF6, 0xF4); // the colour of the number
    readonly ScaleTransform sceneScale = new ScaleTransform(1, 1);
    public void Bump()
    {
        var time = TimeSpan.FromMilliseconds(450);
        var a = new DoubleAnimation(1.12, 1, time) { EasingFunction = new CubicEase() };
        foreach (string n in Nums)
        {
            E<TextBlock>(n).RenderTransform.BeginAnimation(ScaleTransform.ScaleXProperty, a);
            E<TextBlock>(n).RenderTransform.BeginAnimation(ScaleTransform.ScaleYProperty, a);
        }
        sceneScale.BeginAnimation(ScaleTransform.ScaleXProperty, a); sceneScale.BeginAnimation(ScaleTransform.ScaleYProperty, a);
        ink.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(Color.FromRgb(0xFF, 0x7A, 0x50), rest, time));
    }
}

public class Program
{
    [DllImport("user32.dll", SetLastError = true)] static extern bool RegisterHotKey(IntPtr h, int id, int mod, int vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern int GetMessagePos();
    [DllImport("user32.dll")] static extern IntPtr SetCapture(IntPtr h);
    [DllImport("user32.dll")] static extern bool ReleaseCapture();
    [DllImport("user32.dll")] static extern bool GetCursorInfo(ref CursorInfo c);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint flags);

    [DllImport("user32.dll")] static extern IntPtr SetWinEventHook(uint min, uint max, IntPtr module, FrontProc proc, int pid, int thread, uint flags);
    [DllImport("user32.dll")] static extern bool UnhookWinEvent(IntPtr hook);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out int pid);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Rect32 r);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(int access, bool inherit, int pid);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h, int flags, StringBuilder s, ref int n);
    delegate void FrontProc(IntPtr hook, uint ev, IntPtr w, int obj, int child, uint thread, uint time);

    [StructLayout(LayoutKind.Sequential)]
    struct CursorInfo { public int Size, Flags; public IntPtr Cursor; public int X, Y; }
    [StructLayout(LayoutKind.Sequential)]
    struct Rect32 { public int L, T, R, B; }

    Store store;
    ObsServer server;
    Window win, over, note; // note asks whether to count when a game opens
    IntPtr hwnd, overHwnd, noteHwnd;
    Banner banner, preview;
    // the pages are in the card, at the right of the list: start (what to count), home (the Death Count games), add (a game to Death Count), main (the count of a game), edit, set.
    // below: where the settings and the edit page go back to
    FrameworkElement card, pageStart, pageHome, pageAdd, pageMain, pageEdit, pageSet, page, below;
    TextBox count, editName, search, scaleText, addSearch;
    TextBlock today, scaleNote, autoText;
    StackPanel gameList;
    CheckBox overlayToggle;
    ComboBox autoAsk, screens;
    bool filling; // the list of screens is made again
    Button copyUrl;
    Slider scale;
    readonly Button[] keyButtons = new Button[3];
    readonly bool[] keyOk = new bool[3];
    readonly List<RadioButton> swatches = new List<RadioButton>();
    int capturing = -1;
    bool gameFront; // a game window is in front: the keys without Ctrl or Alt count only then, so they still type everywhere else
    FrontProc frontProc; // kept here, so the hook of Windows can call it all the time
    IntPtr frontHook;
    bool moving, clickable; // the banner is dragged; the mouse is on its move icon
    double grabX, grabY; // from the mouse to the corner of the banner, in pixels of the screen
    readonly HashSet<bool> closedGroups = new HashSet<bool>(); // true: the supported games
    readonly HashSet<string> openDlc = new HashSet<string>(); // the games whose DLC rows are open in the list
    bool dlcShown; // the DLC that was chosen last time opens its game once
    readonly Dictionary<Button, TextBlock> rows = new Dictionary<Button, TextBlock>(); // the rows of the list and their totals
    readonly Dictionary<string, Banner> homes = new Dictionary<string, Banner>(); // the banners of the home page, by game id
    HashSet<string> installed = new HashSet<string>(); // the supported games on this computer
    Dictionary<string, byte[]> files; // what the OBS page can load
    // The logos that GameArt copied from Steam, for the OBS page
    void ServeLogos()
    {
        foreach (var g in GameInfo.All)
        {
            string f = GameArt.LogoFile(g.Id);
            try { if (File.Exists(f)) { byte[] b = File.ReadAllBytes(f); lock (files) files["/art/logo-" + g.Id + ".png"] = b; } }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
        foreach (string n in Heads.Names)
        {
            string f = Heads.FileOf(n);
            try { if (File.Exists(f)) { byte[] b = File.ReadAllBytes(f); lock (files) files["/art/head-" + n + ".png"] = b; } }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
    string shownDay, obsUrl;
    Game editing; // null while a new game is made
    readonly Dictionary<string, AutoState> auto = new Dictionary<string, AutoState>(); // by game id
    readonly HashSet<string> allowed = new HashSet<string>(); // open games that the user lets count by themselves
    string noteGame; // the game that the question is about
    int noteLeft; // seconds
    DispatcherTimer saveLater, copyEnd, pointer, scaleEnd, noteTick;
    readonly TextBlock[] tickText = new TextBlock[7];

    [STAThread]
    public static void Main()
    {
        bool first;
        var args = Environment.GetCommandLineArgs();
        int at = Array.IndexOf(args, "--updated");
        if (at > 0 && at + 1 < args.Length) updatedTo = args[at + 1];
        using (var m = new Mutex(true, "GameCounting-" + Store.Dir.ToLowerInvariant().Replace('\\', '/'), out first))
        {
            if (!first && updatedTo != null) // a restart: the old one is closing, so wait for it
            {
                try { first = m.WaitOne(TimeSpan.FromSeconds(15)); }
                catch (AbandonedMutexException) { first = true; }
            }
            if (!first) { Store.ReadLanguage(); MessageBox.Show(Words.Of("Game Counting เปิดอยู่แล้ว ดูที่แถบงานด้านล่าง", "Game Counting is already open. Look at the taskbar."), "Game Counting"); return; }
            try { new Program().Run(); }
            catch (IOException e) { Fatal(e); }
            catch (UnauthorizedAccessException e) { Fatal(e); }
        }
    }
    static void Fatal(Exception e) { MessageBox.Show(Words.Of("เปิดไฟล์ข้อมูลไม่ได้: ", "Cannot open the data file: ") + e.Message, "Game Counting"); }

    static Stream Res(string n) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(n); }
    static byte[] ReadAll(Stream s) { using (s) using (var ms = new MemoryStream()) { s.CopyTo(ms); return ms.ToArray(); } }
    T F<T>(string n) where T : class { return (T)win.FindName(n); }
    static void Show(object e, bool on) { ((UIElement)e).Visibility = on ? Visibility.Visible : Visibility.Collapsed; }
    // Pages slide like cards: going in, the new page comes from the right and the old one leaves to the left; Back is the other way.
    void Slide(FrameworkElement from, FrameworkElement to, bool back, double width)
    {
        var ease = new System.Windows.Media.Animation.CubicEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
        var time = TimeSpan.FromMilliseconds(240); double d = back ? -width : width;
        var tin = new TranslateTransform(d, 0); to.RenderTransform = tin;
        tin.BeginAnimation(TranslateTransform.XProperty, new System.Windows.Media.Animation.DoubleAnimation(d, 0, time) { EasingFunction = ease });
        if (from == null || from == to) return;
        from.Visibility = Visibility.Visible;
        var tout = new TranslateTransform(0, 0); from.RenderTransform = tout;
        var a = new System.Windows.Media.Animation.DoubleAnimation(0, -d, time) { EasingFunction = ease };
        a.Completed += delegate { if (from != page) from.Visibility = Visibility.Collapsed; from.RenderTransform = null; };
        tout.BeginAnimation(TranslateTransform.XProperty, a);
    }
    // The update box arrives: it unfolds from the left edge, its words fade in after it, then the arrow of the button drops into its tray twice.
    void Arrive(Border box)
    {
        var ease = new System.Windows.Media.Animation.CubicEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
        var open = new ScaleTransform(0, 1); box.RenderTransform = open; box.RenderTransformOrigin = new Point(0, 0.5);
        open.BeginAnimation(ScaleTransform.ScaleXProperty, new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(360)) { EasingFunction = ease });
        box.BeginAnimation(UIElement.OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200)));
        var words = F<TextBlock>("UpdateText"); var act = F<Button>("UpdateAct");
        foreach (UIElement u in new UIElement[] { words, act })
            u.BeginAnimation(UIElement.OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(260)) { BeginTime = TimeSpan.FromMilliseconds(u == words ? 260 : 340) });
        var icon = FindIcon(act.Content as DependencyObject);
        if (icon != null)
        {
            var drop = new TranslateTransform(); icon.RenderTransform = drop;
            drop.BeginAnimation(TranslateTransform.YProperty, new System.Windows.Media.Animation.DoubleAnimation(-5, 0, TimeSpan.FromMilliseconds(420))
                { BeginTime = TimeSpan.FromMilliseconds(620), RepeatBehavior = new System.Windows.Media.Animation.RepeatBehavior(2),
                  EasingFunction = new System.Windows.Media.Animation.BounceEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut, Bounces = 1, Bounciness = 3 } });
        }
    }    static System.Windows.Shapes.Path FindIcon(DependencyObject d)
    {
        if (d == null) return null;
        var p = d as System.Windows.Shapes.Path; if (p != null) return p;
        var panel = d as Panel; if (panel != null) foreach (UIElement c in panel.Children) { var r = FindIcon(c); if (r != null) return r; }
        var dec = d as Decorator; if (dec != null) return FindIcon(dec.Child);
        return null;
    }
    void Run()
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
        string notice;
        store = Store.Load(out notice);
        app.Resources["PlainSize"] = 15.0;
        Theme.Apply(app.Resources, "plain", Theme.Colors[0]); // first, because it makes the font addresses valid
        Words.Apply(app.Resources);
        using (var s = Res("Art.xaml")) app.Resources.MergedDictionaries.Add((ResourceDictionary)XamlReader.Load(s));
        app.Resources.MergedDictionaries.Add((ResourceDictionary)XamlReader.Parse(Look.SnowXaml(Encoding.UTF8.GetString(ReadAll(Res("Scenes.xaml"))).TrimStart('\uFEFF')))); // the drawings of the 8 newer games
        using (var s = Res("Main.xaml")) win = (Window)XamlReader.Load(s);
        banner = new Banner(Res("Banner.xaml")); preview = new Banner(Res("Banner.xaml"));
        over = new Window { Title = "Death Count Banner", WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = null, Topmost = true, ShowInTaskbar = false,
            ShowActivated = false, ResizeMode = ResizeMode.NoResize, SizeToContent = SizeToContent.WidthAndHeight, Content = banner.Root };
        MakeNote();
        app.MainWindow = win;
        using (var s = Res("app.ico")) win.Icon = BitmapFrame.Create(s, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);

        // no texts pop up when the mouse rests on something: the user did not want any of them
        EventManager.RegisterClassHandler(typeof(FrameworkElement), FrameworkElement.ToolTipOpeningEvent, new ToolTipEventHandler((s, e) => { e.Handled = true; }));
        card = F<FrameworkElement>("Card"); pageMain = F<FrameworkElement>("PageMain"); pageEdit = F<FrameworkElement>("PageEdit"); pageSet = F<FrameworkElement>("PageSet"); pageHome = F<FrameworkElement>("PageHome");
        pageStart = F<FrameworkElement>("PageStart"); pageAdd = F<FrameworkElement>("PageAdd"); page = below = pageStart; addSearch = F<TextBox>("AddSearch");
        count = F<TextBox>("Count"); editName = F<TextBox>("EditName"); search = F<TextBox>("Search"); gameList = F<StackPanel>("GameList");
        F<Border>("Preview").Child = preview.Root;
        today = F<TextBlock>("Today"); scaleText = F<TextBox>("ScaleText"); scaleNote = F<TextBlock>("ScaleNote"); autoText = F<TextBlock>("AutoText");
        overlayToggle = F<CheckBox>("OverlayToggle"); autoAsk = F<ComboBox>("AutoAsk"); screens = F<ComboBox>("Screens"); copyUrl = F<Button>("CopyUrl"); scale = F<Slider>("OverlayScale");
        for (int i = 0; i < 3; i++) keyButtons[i] = F<Button>("Key" + i);
        foreach (string c in Theme.Colors)
        {
            var b = new RadioButton { Style = (Style)win.FindResource("Swatch"), Background = Theme.Brush(c), Tag = c };
            b.Checked += delegate { ApplyTheme(); };
            swatches.Add(b); F<StackPanel>("Swatches").Children.Add(b);
        }

        saveLater = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        saveLater.Tick += delegate { saveLater.Stop(); Save(); };
        copyEnd = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        copyEnd.Tick += delegate { copyEnd.Stop(); copyUrl.SetResourceReference(ContentControl.ContentProperty, "tCopy"); };
        scaleEnd = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        scaleEnd.Tick += delegate { scaleEnd.Stop(); CheckScale(); };
        var ver = Assembly.GetExecutingAssembly().GetName().Version;
        F<TextBlock>("Version").Text = F<TextBlock>("AppVersion").Text = "v" + ver.ToString(ver.Build == 0 ? 2 : 3);
        pointer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
        pointer.Tick += delegate { WatchPointer(); };

        files = new Dictionary<string, byte[]> { { "/", Encoding.UTF8.GetBytes(Look.SnowHtml(Encoding.UTF8.GetString(ReadAll(Res("overlay.html"))))) } };
        foreach (string f in new[] { "cinzel-700", "trirong-400", "anuphan-400", "anuphan-600", "anuphan-700", "deathdots-400", "vt323-400" })
            files["/fonts/" + f + ".ttf"] = ReadAll(Application.GetResourceStream(new Uri("pack://application:,,,/fonts/" + f + ".ttf")).Stream);
        ServeLogos();
        Action newArt = delegate { GameArt.Forget(); ServeLogos(); FillList(); Refresh(); };
        bool heads = store.Packs.Contains(Heads.Game); // they come with the download of the game (PackWork); here only when that could not get them
        new Thread(delegate ()
        {
            Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
            if (GameArt.FetchAll()) win.Dispatcher.BeginInvoke(newArt);
            if (heads && Heads.Fetch(delegate { })) win.Dispatcher.BeginInvoke(newArt);
        }) { IsBackground = true }.Start();
        server = new ObsServer(files);
        bool served = server.Start(store.Port);
        obsUrl = "http://localhost:" + server.Port + "/";
        copyUrl.IsEnabled = served;

        installed = Library.Find(store.Seen);
        Speak();
        Wire();
        hwnd = new WindowInteropHelper(win).EnsureHandle();
        HwndSource.FromHwnd(hwnd).AddHook(Hook);
        overHwnd = new WindowInteropHelper(over).EnsureHandle();
        HwndSource.FromHwnd(overHwnd).AddHook(MoveHook);
        PlaceWindow(); ApplyScale(); ApplyOverlay();
        // Windows calls Front each time a window comes to the front (no checking every second)
        frontProc = Front;
        frontHook = SetWinEventHook(3, 3, IntPtr.Zero, frontProc, 0, 0, 0); // 3: EVENT_SYSTEM_FOREGROUND, 0: out of context
        gameFront = IsGame(GetForegroundWindow());
        RegisterKeys();

        if (!served) Say(Words.Of("ช่องทางของลิงก์ OBS ถูกโปรแกรมอื่นใช้อยู่", "Another program uses the address of the OBS link"));
        else if (notice != null) Say(notice);
        else if (server.Port != store.Port) Say(string.Format(Words.Of("ลิงก์ OBS เปลี่ยนเป็นเลข {0} ในรอบนี้ ต้องแก้ใน OBS ด้วย", "The OBS link uses number {0} this time. Change it in OBS too."), server.Port));

        var tick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        tick.Tick += delegate
        {
            if (shownDay != Game.DayKey) Refresh();
            // Games can push themselves to the top, so take the top place again.
            if (over.IsVisible) SetWindowPos(overHwnd, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
            if (note.IsVisible) SetWindowPos(noteHwnd, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
        };
        tick.Start();

        foreach (var info in GameInfo.All) // how each game counts comes from its game.json
        {
            Watcher w = info.Count == "memory" ? new HeroWatcher(Path.GetFileNameWithoutExtension(info.Exe), info.Id != Store.SilksongId)
                : info.Count == "save-file" ? (info.Id == "celeste" ? (Watcher)new CelesteWatcher() : new UndertaleWatcher())
                : info.Count == "screen" && info.Screen != null ? (Watcher)new ScreenWatcher(Path.GetFileNameWithoutExtension(info.Exe), info.Screen) : null;
            if (w == null) continue;
            string id = info.Id;
            w.Died += delegate { win.Dispatcher.BeginInvoke(new Action(delegate { if (Counts(id)) Change(store.Current.Base == id ? store.Current : store.Find(id), 1); })); }; // into the chosen DLC, if one is chosen
            w.StateChanged += s => win.Dispatcher.BeginInvoke(new Action(delegate { AutoChanged(id, s); }));
            w.Opened += path => win.Dispatcher.BeginInvoke(new Action(delegate { store.Seen[id] = path; Save(); LookForGames(); }));
            w.Start();
        }
        win.Closing += delegate { CloseNote(); CommitCount(); CommitScale(); saveLater.Stop(); Save(); };
        app.Run(win);
        server.Stop();
        if (frontHook != IntPtr.Zero) UnhookWinEvent(frontHook);
        for (int i = 0; i < 3; i++) UnregisterHotKey(hwnd, i + 1);
    }

    // Locked: at the bottom right of its screen, above the taskbar. Not locked: where the user left it, but always on a screen.
    void PlaceWindow()
    {
        var target = HwndSource.FromHwnd(hwnd).CompositionTarget;
        var px = target.TransformToDevice;
        bool free = !store.Locked && store.WinX != null && store.WinY != null;
        var screen = free ? System.Windows.Forms.Screen.FromRectangle(new System.Drawing.Rectangle((int)(store.WinX.Value * px.M11), (int)(store.WinY.Value * px.M22), (int)(win.Width * px.M11), (int)(win.Height * px.M22)))
            : System.Windows.Forms.Screen.AllScreens.FirstOrDefault(s => s.DeviceName == store.Screen) ?? System.Windows.Forms.Screen.FromPoint(System.Windows.Forms.Cursor.Position);
        var area = screen.WorkingArea;
        Point top = target.TransformFromDevice.Transform(new Point(area.Left, area.Top)), corner = target.TransformFromDevice.Transform(new Point(area.Right, area.Bottom));
        double x = corner.X - win.Width, y = corner.Y - win.Height; // the window has a margin of 12 for its shadow, so there is a small gap
        win.Left = free ? Math.Max(top.X, Math.Min(store.WinX.Value, x)) : x;
        win.Top = Math.Max(top.Y, free ? Math.Min(store.WinY.Value, y) : y);
    }
    void KeepPlace() { store.WinX = win.Left; store.WinY = win.Top; Save(); }
    // The "Pin to bottom right" list: Off, the screen with the mouse, then each screen as "Display n · its name" with its size.
    // The Tag is null for Off, "" for the screen with the mouse, else the screen's device name.
    void FillScreens()
    {
        filling = true;
        screens.Items.Clear();
        var row = (DataTemplate)win.FindResource("ScreenRow");
        screens.Items.Add(new ComboBoxItem { Content = Words.Of("ปิด", "Off"), Tag = null, Foreground = (Brush)win.FindResource("Dim") });
        screens.Items.Add(new ComboBoxItem { Content = Words.Of("จอที่มีเมาส์อยู่", "Display with mouse cursor"), Tag = "" });
        var names = ScreenNames.Get();
        int n = 0;
        foreach (var s in System.Windows.Forms.Screen.AllScreens.OrderBy(s => s.DeviceName, StringComparer.OrdinalIgnoreCase))
        {
            string name; names.TryGetValue(s.DeviceName, out name);
            screens.Items.Add(new ComboBoxItem { ContentTemplate = row, Tag = s.DeviceName, Content = new ScreenChoice {
                Name = Words.Of("จอ ", "Display ") + ++n + (string.IsNullOrEmpty(name) ? (s.Primary ? Words.Of(" · จอหลัก", " · Main") : "") : " · " + name),
                Size = s.Bounds.Width + "×" + s.Bounds.Height } });
        }
        var chosen = screens.Items.Cast<ComboBoxItem>().FirstOrDefault(i => store.Locked ? (string)i.Tag == store.Screen : i.Tag == null);
        if (chosen == null) screens.Items.Add(chosen = new ComboBoxItem { Content = Words.Of("ไม่ได้ต่ออยู่", "Not connected"), Tag = store.Screen }); // it is used again when it comes back
        screens.SelectedItem = chosen;
        filling = false;
    }
    // Puts all texts in the language of the settings. Names that the user typed stay as they are.
    void Speak()
    {
        Words.En = store.Lang == "en";
        Words.Apply(Application.Current.Resources);
        foreach (var b in swatches) System.Windows.Automation.AutomationProperties.SetName(b, Words.Of("สี ", "Colour ") + b.Tag);
        if (store != null && win.IsLoaded) ApplyKinds(); // the words on the cards
        F<TextBox>("ObsUrl").Text = copyUrl.IsEnabled ? obsUrl : Words.Of("ใช้ไม่ได้ในรอบนี้", "Not available now");
        Say(""); FillScreens(); FillList(); Refresh();
    }

    void Wire()
    {
        F<Grid>("Root").MouseLeftButtonDown += (s, e) =>
        {
            Keyboard.ClearFocus(); // ends typing in the number
            if (store.Locked || e.ButtonState != MouseButtonState.Pressed) return;
            win.DragMove(); // ends when the button goes up
            KeepPlace();
        };
        F<Button>("Close").Click += delegate { win.Close(); };
        F<Button>("Min").Click += delegate { win.WindowState = WindowState.Minimized; };
        F<Button>("OpenSet").Click += delegate { Go(pageSet); };
        F<Button>("EditGame").Click += delegate { Edit(store.Current, ""); };
        F<Button>("Back").Click += delegate { Go(Up, true); };
        F<Button>("KindDeath").Click += delegate { Go(pageHome); };
        // the trash is only on the banners of the list (the user's choice), not on the card of the game
        F<Button>("CardRemove").Visibility = Visibility.Collapsed;
        addSearch.TextChanged += delegate { FillAdd(); F<ScrollViewer>("AddScroll").ScrollToTop(); };
        addSearch.GotKeyboardFocus += delegate { F<Border>("AddBox").BorderBrush = Theme.Brush("#8FC7D6"); };
        addSearch.LostKeyboardFocus += delegate { F<Border>("AddBox").BorderBrush = Theme.Brush("#565B69"); };
        addSearch.PreviewKeyDown += (s, e) =>
        {
            if (e.Key != Key.Enter && e.Key != Key.Down) return;
            e.Handled = true;
            var first = F<StackPanel>("AddList").Children.OfType<Button>().FirstOrDefault(b => b.IsEnabled);
            if (first == null) return;
            if (e.Key == Key.Down) first.Focus(); else if (addSearch.Text.Trim() != "") first.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        };
        // a click on an empty place of the list side lets the game go too (rows, buttons and the search box take their own clicks)
        F<DockPanel>("PagePick").MouseLeftButtonDown += delegate { if (page == pageMain) { CommitCount(); Go(pageHome); } };
        F<Button>("NewGame").Click += delegate { Edit(null, search.Text.Trim()); };
        F<Button>("ClearAll").Click += delegate { DropAll(); };
        F<Button>("CreateTyped").Click += delegate { Edit(null, search.Text.Trim()); };
        F<Button>("SearchClear").Click += delegate { search.Text = ""; search.Focus(); };
        search.TextChanged += delegate { FillList(); F<ScrollViewer>("ListScroll").ScrollToTop(); };
        var sortButton = F<Button>("SortList");
        sortButton.Click += delegate { int i = Array.IndexOf(Store.Sorts, store.Sort); store.Sort = Store.Sorts[(i + 1) % Store.Sorts.Length]; Save(); SortTip(); FillList(); }; // each click: the next order
        sortButton.ContextMenu = SortMenu(); // right click: the whole list
        SortTip();
        search.GotKeyboardFocus += delegate { F<Border>("SearchBox").BorderBrush = Theme.Brush("#8FC7D6"); };
        search.LostKeyboardFocus += delegate { F<Border>("SearchBox").BorderBrush = Theme.Brush("#565B69"); };
        search.PreviewKeyDown += (s, e) =>
        {
            if (e.Key != Key.Enter && e.Key != Key.Down) return;
            e.Handled = true;
            var first = gameList.Children.OfType<Button>().FirstOrDefault(b => b.Tag is Game);
            if (first != null && e.Key == Key.Down) first.Focus();
            else if (first != null && search.Text.Trim() != "") first.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); // a game without a count opens its menu
            else if (first == null && e.Key == Key.Enter && search.Text.Trim() != "") Edit(null, search.Text.Trim());
        };
        F<Button>("EditSave").Click += delegate { SaveEdit(); };
        F<Button>("EditDelete").Click += delegate { Delete(editing); };
        editName.KeyDown += (s, e) => { if (e.Key == Key.Enter) SaveEdit(); };
        F<Button>("Plus").Click += delegate { Change(store.Current, 1); };
        F<Button>("Minus").Click += delegate { Change(store.Current, -1); };
        count.PreviewTextInput += (s, e) => { e.Handled = !e.Text.All(c => c >= '0' && c <= '9'); };
        count.GotKeyboardFocus += delegate { count.SelectAll(); };
        count.LostKeyboardFocus += delegate { CommitCount(); };
        count.KeyDown += (s, e) => { if (e.Key == Key.Enter) Keyboard.ClearFocus(); };

        RoutedEventHandler onOff = delegate { if (overlayToggle.IsChecked != store.OverlayOn) ToggleOverlay(); };
        overlayToggle.Checked += onOff; overlayToggle.Unchecked += onOff;
        Part("ShowName", () => store.ShowName, v => store.ShowName = v); Part("ShowTotal", () => store.ShowTotal, v => store.ShowTotal = v);
        Part("ShowToday", () => store.ShowToday, v => store.ShowToday = v); Part("ShowArt", () => store.ShowArt, v => store.ShowArt = v);
        Heads.On = store.Characters; Part("Characters", () => store.Characters, v => Heads.On = store.Characters = v);
        var lang = F<ComboBox>("Lang");
        lang.SelectedIndex = store.Lang == "en" ? 1 : 0;
        lang.SelectionChanged += delegate { store.Lang = lang.SelectedIndex == 1 ? "en" : "th"; Save(); Speak(); };
        foreach (string style in new[] { "A", "B" })
        {
            string st = style;
            var b = F<RadioButton>("Style" + st);
            b.IsChecked = store.Style == st;
            b.Checked += delegate { store.Style = st; Save(); Refresh(); PlaceOverlay(); };
        }
        screens.SelectionChanged += delegate
        {
            if (filling || screens.SelectedItem == null) return;
            var tag = (string)((ComboBoxItem)screens.SelectedItem).Tag;
            store.Locked = tag != null;
            if (store.Locked) { store.Screen = tag; Save(); PlaceWindow(); } else KeepPlace();
        };
        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += delegate { win.Dispatcher.BeginInvoke(new Action(delegate { FillScreens(); PlaceWindow(); })); }; // a screen came or went
        // On game launch: Off, Ask first, Always
        autoAsk.SelectedIndex = !store.AutoOn ? 0 : store.AutoAsk ? 1 : 2;
        autoAsk.SelectionChanged += delegate
        {
            if (autoAsk.SelectedIndex > 0) store.AutoAsk = autoAsk.SelectedIndex == 1;
            if ((autoAsk.SelectedIndex > 0) != store.AutoOn) SetAuto(autoAsk.SelectedIndex > 0); else { Save(); Refresh(); }
        };
        F<Button>("AutoRow").Click += delegate { Allow(store.CurrentId); };
        // the start page: three boxes side by side, or one under the other
        var layout = F<ComboBox>("KindsLayout");
        layout.SelectedIndex = store.KindsLayout == "column" ? 1 : 0; ApplyKinds();
        layout.SelectionChanged += delegate { store.KindsLayout = layout.SelectedIndex == 1 ? "column" : "row"; Save(); ApplyKinds(); };
        var tabs =new[] { "General", "Banner", "Stream", "Keys" };
        foreach (string tab in tabs)
        {
            string open = tab;
            F<RadioButton>("Tab" + open).Checked += delegate { foreach (string t in tabs) Show(F<StackPanel>("Set" + t), t == open); };
        }
        MakeTicks();
        scale.Value = store.Scale * 100;
        scale.ValueChanged += delegate { store.Scale = Math.Round(scale.Value) / 100; ApplyScale(); saveLater.Stop(); saveLater.Start(); };
        // the opacity: the slider, or a number typed in its box (0 to 100)
        var fade = F<Slider>("BannerFade"); var fadeText = F<TextBox>("FadeText");
        Action showFade = delegate { fadeText.Text = ((int)Math.Round(fade.Value)).ToString(CultureInfo.InvariantCulture); };
        fade.Value = Math.Round(store.BannerOpacity * 100); showFade();
        fade.ValueChanged += delegate { store.BannerOpacity = Math.Round(fade.Value) / 100; if (!fadeText.IsKeyboardFocused) showFade(); Refresh(); saveLater.Stop(); saveLater.Start(); };
        Action commitFade = delegate { int v; if (int.TryParse(fadeText.Text, out v)) fade.Value = Math.Max(0, Math.Min(100, v)); showFade(); };
        fadeText.PreviewTextInput += (s, e) => { e.Handled = !e.Text.All(c => c >= '0' && c <= '9'); };
        fadeText.TextChanged += delegate { int v; if (fadeText.IsKeyboardFocused && int.TryParse(fadeText.Text, out v) && v <= 100) fade.Value = v; };
        fadeText.GotKeyboardFocus += delegate { fadeText.SelectAll(); };
        fadeText.LostKeyboardFocus += delegate { commitFade(); };
        fadeText.KeyDown += (s, e) => { if (e.Key == Key.Enter) Keyboard.ClearFocus(); };
        scaleText.PreviewTextInput += (s, e) => { e.Handled = !e.Text.All(c => c >= '0' && c <= '9'); };
        scaleText.TextChanged += delegate { CheckScale(); };
        scaleText.GotKeyboardFocus += delegate { scaleText.SelectAll(); };
        scaleText.LostKeyboardFocus += delegate { CommitScale(); };
        scaleText.KeyDown += (s, e) => { if (e.Key == Key.Enter) Keyboard.ClearFocus(); };
        copyUrl.Click += delegate
        {
            try { Clipboard.SetDataObject(obsUrl, true); copyUrl.Content = Words.Of("คัดลอกแล้ว", "Copied"); copyEnd.Stop(); copyEnd.Start(); }
            catch (ExternalException) { Say(Words.Of("คัดลอกไม่ได้ ลองอีกครั้ง", "Could not copy, try again")); }
        };
        for (int i = 0; i < 3; i++)
        {
            int n = i;
            keyButtons[i].Click += delegate { StartCapture(n); };
            keyButtons[i].LostKeyboardFocus += delegate { if (capturing == n) EndCapture(null); };
        }
        win.PreviewKeyDown += CaptureKey;
        win.KeyDown += (s, e) =>
        {
            if (e.Key == Key.Escape) { if (page == pageStart || search.IsKeyboardFocused) search.Text = ""; else Go(Up, true); }
            // the main + and - keys, when the user is not typing
            else if (page == pageMain && !(Keyboard.FocusedElement is TextBox) && (e.Key == Key.OemPlus || e.Key == Key.OemMinus)) Change(store.Current, e.Key == Key.OemPlus ? 1 : -1);
        };
        win.Activated += delegate { LookForGames(); }; // a game can be installed or removed while the program is open
        win.Deactivated += delegate { if (capturing >= 0) EndCapture(null); };
    }

    void Part(string name, Func<bool> get, Action<bool> set)
    {
        var box = F<CheckBox>(name);
        box.IsChecked = get();
        RoutedEventHandler changed = delegate
        {
            if (box.IsChecked == get()) return;
            set(box.IsChecked == true); // every part can be off, even all 4
            Save(); Refresh();
        };
        box.Checked += changed; box.Unchecked += changed;
    }

    // Asks inside the window: a glass box over the blurred program. Waits for the answer like a message box.
    bool Ask(string title, string q, string yes) { bool ticked; return Ask(title, q, yes, null, null, null, out ticked); }
    // tick: an extra choice under the question; when it is ticked the warning shows and the button says yesTicked
    bool Ask(string title, string q, string yes, string tick, string warn, string yesTicked, out bool ticked)
    {
        var layer = F<Grid>("AskLayer"); var root = (Panel)layer.Parent;
        F<TextBlock>("AskTitle").Text = title; F<TextBlock>("AskText").Text = q;
        var no = F<Button>("AskNo"); var ok = F<Button>("AskYes");
        no.Content = Words.Of("ยกเลิก", "Cancel"); ok.Content = yes;
        var more = F<StackPanel>("AskMore"); var box = F<CheckBox>("AskTick"); var warnBox = F<Border>("AskWarn");
        Show(more, tick != null); box.IsChecked = false; warnBox.Visibility = Visibility.Hidden;
        F<TextBlock>("AskTickText").Text = tick ?? ""; F<TextBlock>("AskWarnText").Text = warn ?? "";
        RoutedEventHandler onTick = delegate { bool on = box.IsChecked == true; warnBox.Visibility = on ? Visibility.Visible : Visibility.Hidden; ok.Content = on && yesTicked != null ? yesTicked : yes; };
        box.Checked += onTick; box.Unchecked += onTick;
        bool answer;
        try { answer = AskWait(layer, root, no, ok); }
        finally { box.Checked -= onTick; box.Unchecked -= onTick; Show(more, false); }
        ticked = tick != null && box.IsChecked == true;
        return answer;
    }
    bool AskWait(Grid layer, Panel root, Button no, Button ok)
    {
        foreach (UIElement e in root.Children) if (e != layer) e.Effect = new System.Windows.Media.Effects.BlurEffect { Radius = 14 };
        var frame = new DispatcherFrame(); bool answer = false;
        RoutedEventHandler onYes = delegate { answer = true; frame.Continue = false; }, onNo = delegate { frame.Continue = false; };
        MouseButtonEventHandler onBack = (s, e) => { if (e.OriginalSource == layer) frame.Continue = false; };
        KeyEventHandler onKey = (s, e) => { if (e.Key == Key.Escape) { frame.Continue = false; e.Handled = true; } };
        EventHandler onClose = delegate { frame.Continue = false; };
        ok.Click += onYes; no.Click += onNo; layer.MouseLeftButtonDown += onBack; win.PreviewKeyDown += onKey; win.Closed += onClose;
        layer.Visibility = Visibility.Visible; no.Focus();
        try { Dispatcher.PushFrame(frame); }
        finally
        {
            ok.Click -= onYes; no.Click -= onNo; layer.MouseLeftButtonDown -= onBack; win.PreviewKeyDown -= onKey; win.Closed -= onClose;
            layer.Visibility = Visibility.Collapsed;
            foreach (UIElement e in root.Children) e.Effect = null;
        }
        return answer;
    }
    // No floating messages any more (user, 20 Dec 2026): they covered the page. Each call still says what it wanted to tell,
    // so every message can get its own place later; until then nothing shows.
    void Say(string t) { }

    // ---- the start page ----
    void ApplyKinds()
    {
        var kinds = F<System.Windows.Controls.Primitives.UniformGrid>("Kinds");
        bool row = store.KindsLayout != "column";
        kinds.Rows = row ? 1 : 3; kinds.Columns = row ? 3 : 1;
        kinds.Width = 306; kinds.Height = 339; // both fill the same space: three wide cards of 300 x 107 one under the other, or three tall cards of 96 x 333 side by side
        kinds.VerticalAlignment = VerticalAlignment.Top;
        kinds.Margin = new Thickness(17, 32, 17, 0);
        F<Button>("KindDeath").Content = KindCard("death", "Death Count", true, row);
        F<Button>("KindTime").Content = KindCard("time", "Playtime", false, row);
        F<Button>("KindDay").Content = KindCard("day", "Day Count", false, row);
        foreach (var n in new[] { "KindDeath", "KindTime", "KindDay" })
        {
            var b = F<Button>(n); b.Template = bare; b.Cursor = b.IsEnabled ? Cursors.Hand : null;
            System.Windows.Automation.AutomationProperties.SetName(b, n == "KindDeath" ? "Death Count" : n == "KindTime" ? "Playtime" : "Day Count");
        }
        ShowKindGames();
    }
    // A button with no look of its own: the card is all of it.
    static readonly ControlTemplate bare = new ControlTemplate(typeof(Button)) { VisualTree = new FrameworkElementFactory(typeof(ContentPresenter)) };
    TextBlock kindNum, kindUnit; int kindGames;
    void ShowKindGames()
    {
        if (kindNum == null) return;
        kindNum.Text = kindGames.ToString(CultureInfo.InvariantCulture);
        kindUnit.Text = Words.Of("เกม", kindGames == 1 ? "game" : "games");
    }
    static ImageSource ArtOf(string name) { return new BitmapImage(new Uri("pack://application:,,,/art/" + name)); }
    // The Iron Relic cards (the style the user chose): an iron frame with its scene, a round medal with the icon,
    // the name in Cinzel, and for Death Count a big glowing red number. Playtime and Day Count are grey with an iron "Coming soon" plate.
    // row: three small cards side by side, the scene cut from the right and the medal on top; else three wide cards one under the other.
    FrameworkElement KindCard(string kind, string title, bool on, bool row)
    {
        var cinzel = new FontFamily(new Uri("pack://application:,,,/"), "./fonts/#Cinzel");
        var root = new Grid { ClipToBounds = true };
        // the tall card has its own art: the same frame and corners, the scene in its lower part
        root.Children.Add(new Border { CornerRadius = new CornerRadius(6), ClipToBounds = true, Background = new ImageBrush(ArtOf((row ? "kind-tall-" : "kind-card-") + kind + ".png")) { Stretch = Stretch.Fill } });
        var hover = new Border { CornerRadius = new CornerRadius(6), Background = Theme.Brush("#1AFFE6B0"), Visibility = Visibility.Hidden, IsHitTestVisible = false };
        root.Children.Add(hover);
        root.MouseEnter += delegate { if (on) hover.Visibility = Visibility.Visible; };
        root.MouseLeave += delegate { hover.Visibility = Visibility.Hidden; };
        // the medal and its icon
        double ms = row ? 54 : 58;
        var medal = new Grid { Width = ms, Height = ms };
        medal.Children.Add(new Image { Source = ArtOf(on ? "kind-medal.png" : "kind-medal-dim.png"), Stretch = Stretch.Uniform });
        UIElement icon;
        if (kind == "death") icon = new System.Windows.Shapes.Path { Data = (Geometry)win.FindResource("Skull"), Fill = Theme.Brush("#F6DCCB"), Stretch = Stretch.Uniform, Width = ms * 0.36, Height = ms * 0.36,
            Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Color.FromRgb(255, 80, 60), BlurRadius = 10, ShadowDepth = 0, Opacity = 0.8 } };
        else icon = new System.Windows.Shapes.Path { Style = (Style)win.FindResource("Stroke"), Stroke = Theme.Brush("#9AA0A9"), StrokeThickness = 1.6, Stretch = Stretch.Uniform, Width = ms * 0.36, Height = ms * 0.36,
            Data = Geometry.Parse(kind == "time" ? "M11,1 A10,10 0 1 1 10.99,1 M11,6 V11 L15,13" : "M2,5 H20 V20 H2 Z M2,10 H20 M7,1 V6 M15,1 V6") };
        ((FrameworkElement)icon).HorizontalAlignment = HorizontalAlignment.Center; ((FrameworkElement)icon).VerticalAlignment = VerticalAlignment.Center;
        medal.Children.Add(icon);
        var name = new TextBlock { Text = row ? title.Replace(" ", "\n") : title, FontFamily = cinzel, FontWeight = FontWeights.Bold, FontSize = row ? 15 : 19, TextTrimming = TextTrimming.CharacterEllipsis,
            TextAlignment = TextAlignment.Center, LineHeight = row ? 17 : double.NaN,
            Foreground = on ? (Brush)new LinearGradientBrush(Color.FromRgb(0xF7, 0xE4, 0xA8), Color.FromRgb(0xC9, 0x9A, 0x4E), 90) : Theme.Brush("#B9BDC5"),
            Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.Black, BlurRadius = 4, ShadowDepth = 1.5, Opacity = 0.9 } };
        FrameworkElement under;
        if (on)
        {
            var line = new StackPanel { Orientation = row ? Orientation.Vertical : Orientation.Horizontal }; // tall card: the word under the number
            kindNum = new TextBlock { FontFamily = cinzel, FontWeight = FontWeights.Bold, FontSize = 30, Foreground = Theme.Brush("#FF5A46"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, -4, 0, -2),
                Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Color.FromRgb(255, 40, 20), BlurRadius = 14, ShadowDepth = 0, Opacity = 0.9 } };
            kindUnit = new TextBlock { FontWeight = FontWeights.Bold, FontSize = row ? 12 : 13, Foreground = Theme.Brush("#EDE3CF"), VerticalAlignment = VerticalAlignment.Center, Margin = row ? new Thickness(0, 0, 0, 0) : new Thickness(8, 2, 0, 0) };
            if (row) { kindNum.HorizontalAlignment = kindUnit.HorizontalAlignment = HorizontalAlignment.Center; kindNum.FontSize = 40; kindNum.Margin = new Thickness(0, -6, 0, -4); }
            if (Words.En) kindUnit.FontFamily = cinzel;
            line.Children.Add(kindNum); line.Children.Add(kindUnit);
            under = line;
        }
        else
        {
            // the iron plate
            var plate = new Border { CornerRadius = new CornerRadius(2), BorderThickness = new Thickness(1), BorderBrush = Theme.Brush("#8A9099"), Padding = new Thickness(row ? 5 : 8, 1, row ? 5 : 8, 1),
                Background = new LinearGradientBrush(Color.FromRgb(0x5C, 0x61, 0x6A), Color.FromRgb(0x2A, 0x2E, 0x34), 90), HorizontalAlignment = HorizontalAlignment.Left,
                Child = new TextBlock { Text = Words.Of("เร็วๆ นี้", "COMING SOON"), FontSize = row ? 9 : 10.5, FontWeight = FontWeights.Bold, Foreground = Theme.Brush("#D5D8DE") } };
            if (Words.En) ((TextBlock)plate.Child).FontFamily = cinzel;
            under = plate;
        }
        if (row)
        {
            // at the top: the medal and the name on two lines. At the bottom, over the scene: the number with the word under it,
            // or the plate. Both sit in one box of a fixed size, so the plate is where the number is on the next card.
            var stack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 26, 0, 0) };
            medal.HorizontalAlignment = HorizontalAlignment.Center; stack.Children.Add(medal);
            name.HorizontalAlignment = HorizontalAlignment.Center; name.Margin = new Thickness(4, 10, 4, 0); stack.Children.Add(name);
            root.Children.Add(stack);
            var foot = new Grid { Height = 64, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(6, 0, 6, 30) };
            under.HorizontalAlignment = HorizontalAlignment.Center; under.VerticalAlignment = VerticalAlignment.Center; foot.Children.Add(under);
            root.Children.Add(foot);
        }
        else
        {
            medal.HorizontalAlignment = HorizontalAlignment.Left; medal.VerticalAlignment = VerticalAlignment.Center; medal.Margin = new Thickness(16, 0, 0, 0);
            root.Children.Add(medal);
            var stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(88, 0, 70, 0) };
            stack.Children.Add(name); under.Margin = new Thickness(0, on ? 2 : 8, 0, 0); stack.Children.Add(under);
            root.Children.Add(stack);
        }
        return root;
    }


    // ---- the update ----
    // The box at the bottom of the start page. It stays hidden until the real updater (GitHub Releases, not built yet) finds a new version
    // and calls SetUpdate("ready"); then loading (with % in the button), restarting, failed or done.
    static string updatedTo; // the version given by --updated after a restart, for the line that says it is done
    string update = ""; // "": nothing to show, ready, loading, restarting, failed, done
    void SetUpdate(string s)
    {
        update = s;
        var box = F<Border>("UpdateBox"); var act = F<Button>("UpdateAct"); var text = F<TextBlock>("UpdateText");
        bool busy = s == "loading" || s == "restarting";
        bool was = box.Visibility == Visibility.Visible;
        Show(box, s != ""); Show(act, s == "ready" || s == "failed" || busy);
        if (s == "ready" && !was) Arrive(box);
        act.IsHitTestVisible = act.Focusable = !busy; // while it works, the button only shows how far it is
        text.Text = s == "ready" ? Words.Of("มีเวอร์ชันใหม่แล้ว", "New version released") : s == "failed" ? Words.Of("อัปเดตไม่สำเร็จ", "Update failed")
            : busy ? "GameCounting.exe"
            : s == "done" ? string.Format(Words.Of("✓ อัปเดตเป็น v{0} แล้ว", "✓ Updated to v{0}"), updatedTo) : "";
        updatePct = null;
        text.FontSize = busy ? 11.5 : 12.5; // while it works: the file name, with its size on a line under it
        var size = F<TextBlock>("UpdateSize"); Show(size, busy); size.Text = ""; // the real updater fills in the size
        act.Content = s == "loading" ? Busy(false) : s == "restarting" ? Busy(true) : s == "ready" ? Idle(false) : Idle(true);
    }
    TextBlock updatePct; // the number in the button while it downloads
    // What the button shows while it works: a turning icon, and the % beside it (the number has a fixed width, so the icon does not move).
    // restart: the round arrow of Restarting, with no number.
    // The icons of the button, one for each thing it does:
    // Update = an arrow down into a tray (get the new version), Retry = a round arrow back,
    // Updating = the same arrow, dropping again and again, Restarting = a round arrow that turns.
    const string IconGet = "M6,0.8 V7.4 M3.2,4.8 L6,7.6 L8.8,4.8 M1,8.6 V11 H11 V8.6";
    const string IconRetry = "M1.6,3.2 A5,5 0 1 1 1,6.5 M1.2,0.6 V3.4 H4";
    const string IconRestart = "M10.5,3.2 A5,5 0 1 0 11,6.5 M10.8,0.6 V3.4 H8";
    static System.Windows.Shapes.Path UpdIcon(string data)
    {
        return new System.Windows.Shapes.Path { Width = 12, Height = 12, Stroke = Theme.Brush("#17181D"), StrokeThickness = 1.7, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round, Data = Geometry.Parse(data), VerticalAlignment = VerticalAlignment.Center, RenderTransformOrigin = new Point(0.5, 0.5) };
    }
    // At rest: the icon and the word
    FrameworkElement Idle(bool retry)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        row.Children.Add(UpdIcon(retry ? IconRetry : IconGet));
        row.Children.Add(new TextBlock { Text = retry ? Words.Of("ลองใหม่", "Retry") : Words.Of("อัปเดต", "Update"), Margin = new Thickness(5, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        return row;
    }
    FrameworkElement Busy(bool restart)
    {
        var icon = UpdIcon(IconRestart);
        icon.RenderTransform = new RotateTransform();
        icon.RenderTransform.BeginAnimation(RotateTransform.AngleProperty,
            new System.Windows.Media.Animation.DoubleAnimation(0, 360, TimeSpan.FromSeconds(1.1)) { RepeatBehavior = System.Windows.Media.Animation.RepeatBehavior.Forever });
        var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        row.Children.Add(icon);
        // the % has a fixed width, so the icon does not move while it runs
        var words = new TextBlock { Text = restart ? Words.Of("รีสตาร์ท", "Restarting") : "0%", Margin = new Thickness(6, 0, 0, 0), FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        if (!restart) { words.Width = 34; updatePct = words; }
        row.Children.Add(words);
        return row;
    }

    void Save()
    {
        try { store.Save(); }
        catch (IOException e) { Say(Words.Of("บันทึกไม่ได้: ", "Cannot save: ") + e.Message); }
        catch (UnauthorizedAccessException e) { Say(Words.Of("บันทึกไม่ได้: ", "Cannot save: ") + e.Message); }
    }

    // ---- pages ----
    void Go(FrameworkElement to, bool back = false)
    {
        Keyboard.ClearFocus();
        var from = page;
        if (from == pageMain && to == pageHome) back = true; // letting a game go is going back: the card leaves to the right
        page = to;
        if (to != pageEdit && to != pageSet) below = to;
        foreach (var p in new[] { pageStart, pageHome, pageAdd, pageMain, pageEdit, pageSet }) Show(p, p == to);
        if (from != null && from != to && win.IsLoaded) Slide(from, to, back, card.ActualWidth > 0 ? card.ActualWidth : 340);
        Say("");
        Refresh();
        if (to == pageHome) F<ScrollViewer>("HomeScroll").ScrollToTop();
    }
    FrameworkElement Up { get { return page == pageMain || page == pageAdd ? pageHome : page == pageHome ? pageStart : below; } } // where Back and Esc go
    bool AtHome { get { return below != pageMain; } } // no game is chosen
    // Counting kinds belong to the game; a DLC counts with its game.
    bool Counted(Game g) { return store.Find(g.Base).Counters.Contains("death"); }
    // The pack of a built-in game: it must be downloaded before the game can do anything. A DLC uses the pack of its game; the user's own games need none.
    // The themes are in the program. The download gets the pictures from Steam (logo, icon, the heads of Cuphead), so the game is complete
    // when it opens. A picture that does not come never stops the download: the theme shows without it.
    bool Ready(Game g) { return !g.Auto || store.Packs.Contains(g.Base); }
    // A downloaded theme comes ready: every kind of counting that works is added at once (Death Count now; Playtime and Day Count when they come).
    // Death Count is the one on the banner, as the banner shows one at a time.
    void GetPack(Game g)
    {
        if (!store.Packs.Contains(g.Base)) store.Packs.Add(g.Base);
        var main = store.Find(g.Base);
        if (main != null) foreach (var k in WorkingKinds) if (!main.Counters.Contains(k)) main.Counters.Add(k);
        Save();
    }
    static readonly string[] WorkingKinds = { "death" };
    // After a download: only while a game is open, the new one opens in its place. On the page of the banners, its banner
    // is there now (the list was filled again): the page scrolls to it and it lights up once. Anywhere else nothing opens.
    void Opened(Game g)
    {
        var main = store.Find(g.Base);
        if (main == null || !Counted(main)) return;
        if (page == pageMain) { Pick(main); return; }
        if (page != pageHome) return;
        win.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate
        {
            Banner b;
            if (page != pageHome || !homes.TryGetValue(main.Id, out b)) return;
            var box = b.Root.Parent as Grid; if (box == null) return;
            var sv = F<ScrollViewer>("HomeScroll");
            double y = box.TranslatePoint(new Point(), sv).Y;
            double to = Math.Max(0, Math.Min(sv.ScrollableHeight, sv.VerticalOffset + y - (sv.ViewportHeight - box.ActualHeight) / 2)); // in the middle, where it can
            ScrollSoft(sv, to);
            var ring = new Border { BorderThickness = new Thickness(2), BorderBrush = Theme.Brush("#8FD3E6"), CornerRadius = new CornerRadius(4), IsHitTestVisible = false, Margin = new Thickness(-1) };
            box.Children.Add(ring);
            var fade = new System.Windows.Media.Animation.DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(900)) { BeginTime = TimeSpan.FromMilliseconds(900) };
            fade.Completed += delegate { box.Children.Remove(ring); };
            ring.BeginAnimation(UIElement.OpacityProperty, fade);
        }));
    }
    // A scroll that glides to its place instead of a jump
    static void ScrollSoft(ScrollViewer sv, double to)
    {
        double from = sv.VerticalOffset; if (Math.Abs(to - from) < 1) return;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(15) };
        t.Tick += delegate
        {
            double p = Math.Min(1, clock.ElapsedMilliseconds / 380.0), e = 1 - Math.Pow(1 - p, 3);
            sv.ScrollToVerticalOffset(from + (to - from) * e);
            if (p >= 1) t.Stop();
        };
        t.Start();
    }
    // Under the mouse a game row shows a very faint frame and band, so the eye knows which row it is on.
    // The band goes only on a row with no colour of its own (the chosen row and a download row keep theirs).
    static void Faint(Button row)
    {
        var band = Theme.Brush("#0DFFFFFF");
        row.BorderThickness = new Thickness(1); row.BorderBrush = Brushes.Transparent;
        row.MouseEnter += delegate {
            row.BorderBrush = Theme.Brush("#2EFFFFFF");
            var now = row.Background as SolidColorBrush;
            if (now == null || now.Color.A == 0) row.Background = band;
        };
        row.MouseLeave += delegate { row.BorderBrush = Brushes.Transparent; if (row.Background == band) row.Background = Brushes.Transparent; };
    }
    void DropPack(Game g)
    {
        var b = store.Find(g.Base);
        // a DLC counts in its own entry, so "everything" is the game and its DLCs
        var family = store.Games.Where(x => x.Base == b.Id).ToList();
        int all = family.Sum(x => x.Total);
        bool wipe;
        if (!Ask(Words.Of("เลิกโหลด", "Remove download"),
                string.Format(Words.Of("เลิกโหลด {0}?\nยอด {1} ครั้งยังอยู่ โหลดกลับมาเมื่อไหร่ก็ได้", "Remove {0}?\nYour {1} deaths stay. Download it again anytime."), b.Name, all),
                Words.Of("เลิกโหลด", "Remove"),
                Words.Of("ลบยอดด้วย", "Delete the counts too"),
                string.Format(Words.Of("⚠ ยอด {0} ครั้งจะหายไปเลย กู้คืนไม่ได้", "⚠ All {0} deaths will be gone for good."), all),
                Words.Of("ลบทั้งหมด", "Delete all"), out wipe)) return;
        if (wipe) foreach (var x in family) { x.Total = 0; if (x.Days != null) x.Days.Clear(); if (x.Counters != null) x.Counters.Clear(); x.Nick = null; }
        store.Packs.Remove(b.Id);
        allowed.Remove(b.Id); // an open game stops counting too
        Save(); FillList();
        if (page == pageMain && store.Current.Base == b.Id) Go(pageHome); else Refresh();
    }
    // The bin next to New game: the same question as for one game, for every built-in game at once. The user's own games are not touched.
    void DropAll()
    {
        CommitCount();
        var all = store.Games.Where(x => x.Auto).ToList();
        int sum = all.Sum(x => x.Total);
        bool wipe;
        if (!Ask(Words.Of("เลิกโหลดทุกเกม", "Remove all downloads"),
                string.Format(Words.Of("เลิกโหลดทุกเกม?\nยอดรวม {0} ครั้งยังอยู่ โหลดกลับมาเมื่อไหร่ก็ได้\nเกมที่สร้างเองไม่ถูกลบ", "Remove every downloaded game?\nYour {0} deaths stay. Download again anytime.\nGames you made are not touched."), sum),
                Words.Of("เลิกโหลด", "Remove"),
                Words.Of("ลบยอดของทุกเกมด้วย", "Delete the counts of every game too"),
                string.Format(Words.Of("⚠ ยอดรวม {0} ครั้งจะหายไปเลย กู้คืนไม่ได้", "⚠ All {0} deaths will be gone for good."), sum),
                Words.Of("ลบทั้งหมด", "Delete all"), out wipe)) return;
        if (wipe) foreach (var x in all) { x.Total = 0; if (x.Days != null) x.Days.Clear(); if (x.Counters != null) x.Counters.Clear(); x.Nick = null; }
        store.Packs.Clear();
        foreach (var x in all) allowed.Remove(x.Id); // open games stop counting too
        Save(); FillList();
        if (!AtHome && store.Current.Auto) Go(pageHome); else Refresh();
    }
    // A game that is not downloaded has nothing on its row. Under the mouse (or the keyboard) the whole row turns into one Download slot,
    // which stays while the pack comes. left = how far the row's padding reaches before the line, so the slot covers the row.
    Grid PackCover(Button row, Grid line, double left, out UIElement label)
    {
        var cover = new Grid { Height = row.Height - 6, Margin = new Thickness(-left + 4, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, ClipToBounds = true, IsHitTestVisible = false, Visibility = Visibility.Hidden };
        Grid.SetColumnSpan(cover, 3);
        // the first look (word in the middle), but see-through so the game under it still shows
        cover.Children.Add(new System.Windows.Shapes.Rectangle { RadiusX = 6, RadiusY = 6, Stroke = Theme.Brush("#998FD3E6"), StrokeThickness = 1, Fill = Theme.Brush("#B31E2F38"), SnapsToDevicePixels = true });
        var say = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        say.Children.Add(new System.Windows.Shapes.Path { Data = Geometry.Parse("M5,0 V8 M1.5,4.5 L5,8 L8.5,4.5 M0,11 H10"), Stroke = Theme.Brush("#8FD3E6"), StrokeThickness = 1.5, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            Width = 10, Height = 11, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center });
        say.Children.Add(new TextBlock { Text = Words.Of("ดาวน์โหลด", "Download"), FontSize = 13.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Brush("#8FD3E6"), VerticalAlignment = VerticalAlignment.Center });
        cover.Children.Add(say);
        line.Children.Add(cover);
        label = say;
        Action sync = delegate
        {
            if (!row.IsEnabled) return; // downloading: it stays
            cover.Visibility = row.IsMouseOver || row.ContextMenu != null && row.ContextMenu.IsOpen ? Visibility.Visible : Visibility.Hidden;
        };
        row.MouseEnter += delegate { sync(); }; row.MouseLeave += delegate { sync(); };
        row.GotKeyboardFocus += delegate { sync(); }; row.LostKeyboardFocus += delegate { sync(); };
        row.ContextMenuClosing += delegate { win.Dispatcher.BeginInvoke(sync); };
        return cover;
    }
    // A game that is not installed: under the mouse (or the keyboard) a faint download arrow shows over its logo.
    // The name stays readable; nothing else in the row moves.
    Grid HoverPack(Button row, FrameworkElement tile, TextBlock note, out UIElement icon)
    {
        var inside = new Grid { IsHitTestVisible = false, Visibility = Visibility.Hidden, HorizontalAlignment = tile.HorizontalAlignment, VerticalAlignment = tile.VerticalAlignment,
            Margin = tile.Margin, LayoutTransform = tile.LayoutTransform };
        inside.SetBinding(FrameworkElement.WidthProperty, new System.Windows.Data.Binding("ActualWidth") { Source = tile });
        inside.SetBinding(FrameworkElement.HeightProperty, new System.Windows.Data.Binding("ActualHeight") { Source = tile });
        inside.Children.Add(new Border { CornerRadius = new CornerRadius(4), Background = Theme.Brush("#8011161C") });
        var arrow = new System.Windows.Shapes.Path { Data = Geometry.Parse("M7,0.8 V10 M3,6.2 L7,10.2 L11,6.2 M1,13.2 H13"), Stroke = Theme.Brush("#D98FD3E6"), StrokeThickness = 1.8,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round, Width = 14, Height = 14,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        inside.Children.Add(arrow);
        icon = arrow;
        double dim = tile.Opacity;
        Action sync = delegate
        {
            if (!row.IsEnabled) return; // downloading: it stays
            bool on = row.IsMouseOver || row.ContextMenu != null && row.ContextMenu.IsOpen; // not the keyboard focus: a clicked row keeps it, and its blue stayed
            inside.Visibility = on ? Visibility.Visible : Visibility.Hidden;
            tile.Opacity = on ? 0.85 : dim;
            // the whole row says it: a soft blue band, and the line under the name asks for the click
            row.Background = Theme.Brush(on ? "#268FD3E6" : "Transparent"); // ClearValue gave back the colour of a button
            if (note != null) { note.Text = on ? Words.Of("คลิกเพื่อดาวน์โหลด", "Download Assets") : NotHere(); note.Foreground = Theme.Brush(on ? "#8FD3E6" : "#8F939F"); }
        };
        row.IsEnabledChanged += delegate
        {
            if (row.IsEnabled) return; // it starts to download: the cover stays while the bar fills it
            inside.Visibility = Visibility.Visible; tile.Opacity = 0.85; row.Background = Theme.Brush("#268FD3E6");
            if (note != null) { note.Text = Words.Of("กำลังดาวน์โหลด…", "Downloading…"); note.Foreground = Theme.Brush("#8FD3E6"); }
        };
        row.MouseEnter += delegate { sync(); }; row.MouseLeave += delegate { sync(); };
        row.GotKeyboardFocus += delegate { sync(); }; row.LostKeyboardFocus += delegate { sync(); };
        row.ContextMenuClosing += delegate { win.Dispatcher.BeginInvoke(sync); };
        return inside;
    }
    // Before the pack, an installed game asks to be downloaded: a download button where its number box goes, and a soft blue "Not downloaded".
    // A little quieter than a downloaded game, never louder. A game that is not installed keeps its "Not installed".
    void NotReady(FrameworkElement tile, TextBlock name, StackPanel text, bool part)
    {
        tile.Opacity = 0.75; name.Foreground = Theme.Brush("#C9CCD3");
        if (!part) text.Children.Add(new TextBlock { Text = Words.Of("ยังไม่โหลด", "Require Assets"), FontSize = 12, FontWeight = FontWeights.Normal, Foreground = Theme.Brush("#7FAFBC") });
    }
    // The download button of an installed game: the size of the number box, a soft blue that gets brighter under the mouse.
    Grid PackBox(Button row, out UIElement icon)
    {
        var inside = new Grid { Height = 24, Width = 74, ClipToBounds = true, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
        var edge = new System.Windows.Shapes.Rectangle { RadiusX = 5, RadiusY = 5, Stroke = Theme.Brush("#668FD3E6"), StrokeThickness = 1, Fill = Theme.Brush("#148FD3E6"), SnapsToDevicePixels = true };
        inside.Children.Add(edge);
        icon = new System.Windows.Shapes.Path { Data = Geometry.Parse("M5,0 V8 M1.5,4.5 L5,8 L8.5,4.5 M0,11 H10"), Stroke = Theme.Brush("#8FD3E6"), StrokeThickness = 1.5, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            Width = 10, Height = 11, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        inside.Children.Add(icon);
        row.MouseEnter += delegate { edge.Fill = Theme.Brush("#338FD3E6"); edge.Stroke = Theme.Brush("#B38FD3E6"); };
        row.MouseLeave += delegate { edge.Fill = Theme.Brush("#148FD3E6"); edge.Stroke = Theme.Brush("#668FD3E6"); };
        return inside;
    }
    // Adding a kind is local and instant: the looks are in the program, so it cannot fail.
    void AddDeath(Game g, bool show)
    {
        var b = store.Find(g.Base);
        if (!b.Counters.Contains("death")) { b.Counters.Add("death"); Save(); FillList(); }
        if (!show) return;
        if (page == pageStart || page == pageHome || page == pageAdd) Go(pageHome); else Refresh();
        Say(string.Format(Words.Of("เพิ่ม {0} ใน Death Count แล้ว", "{0} is in Death Count now"), b.Name));
    }
    void OpenAdd()
    {
        addSearch.Text = "";
        FillAdd();
        Go(pageAdd);
        F<ScrollViewer>("AddScroll").ScrollToTop();
        addSearch.Focus();
    }
    // A thing that leaves the list: it fades and shrinks down to nothing (the space below closes with it), then done runs.
    void Collapse(FrameworkElement e, Action done)
    {
        e.IsHitTestVisible = false;
        var ease = new System.Windows.Media.Animation.CubicEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseIn };
        var t = TimeSpan.FromMilliseconds(260);
        var scale = new ScaleTransform(1, 1);
        e.LayoutTransform = scale;
        e.RenderTransformOrigin = new Point(0.5, 0.5);
        var squeeze = new System.Windows.Media.Animation.DoubleAnimation(1, 0, t) { EasingFunction = ease };
        squeeze.Completed += delegate { done(); };
        e.BeginAnimation(UIElement.OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(200)));
        e.BeginAnimation(FrameworkElement.MarginProperty, new System.Windows.Media.Animation.ThicknessAnimation(e.Margin, new Thickness(0), t) { EasingFunction = ease });
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, new System.Windows.Media.Animation.DoubleAnimation(1, 0.96, t) { EasingFunction = ease });
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, squeeze);
    }
    // Taking a game out of Death Count keeps its deaths: adding it again shows the same numbers.
    void RemoveDeath(Game g)
    {
        var b = store.Find(g.Base);
        if (!b.Counters.Remove("death")) return;
        allowed.Remove(b.Id); // an open game stops counting too
        Save(); FillList();
        if (page == pageMain && store.Current.Base == b.Id) Go(pageHome); else Refresh(); // its page counts nothing now
        Say(string.Format(Words.Of("เอา {0} ออกจาก Death Count แล้ว ยอดเดิมยังเก็บไว้", "{0} left Death Count. Its counts are kept."), b.Name));
    }
    // The menu of a game that counts nothing yet: the kinds of counting. Only Death Count works now.
    ContextMenu KindMenu(Game g)
    {
        var menu = new ContextMenu { Style = (Style)win.FindResource("Menu") };
        KindItems(menu, g);
        return menu;
    }
    // The kinds of counting, with a check on the ones the game uses. A click turns a kind on or off.
    void KindItems(ContextMenu menu, Game g)
    {
        foreach (string kind in new[] { "Death Count", "Time", "Day" })
        {
            bool works = kind == "Death Count", on = works && Counted(g);
            var head = new DockPanel { MinWidth = 170 };
            var check = new TextBlock { Text = on ? "✓" : "", Width = 18, VerticalAlignment = VerticalAlignment.Center };
            var note = new TextBlock { Text = works ? "" : Words.Of("เร็วๆ นี้", "Coming soon"), FontSize = 12, Foreground = Theme.Brush("#B0B3BD"), Margin = new Thickness(14, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(check, Dock.Left); DockPanel.SetDock(note, Dock.Right);
            head.Children.Add(check); head.Children.Add(note);
            head.Children.Add(new TextBlock { Text = kind, VerticalAlignment = VerticalAlignment.Center });
            var item = new MenuItem { Header = head, Style = (Style)win.FindResource("MenuRow"), IsEnabled = works };
            System.Windows.Automation.AutomationProperties.SetName(item, (on ? "✓ " : "") + kind);
            if (works) item.Click += delegate { win.Dispatcher.BeginInvoke(new Action(delegate { if (Counted(g)) RemoveDeath(g); else AddDeath(g, true); })); };
            menu.Items.Add(item);
        }
    }

    // ---- the kinds beside the menu ----
    // A box at the right of the menu: one line per kind of counting. A kind that the game has shows its real badge, with its number,
    // and an x that takes it out. A kind that it has not is a dashed + that loads it right there. Time and Day come later.
    // The list and pages behind the menu change after it closes, so the menu does not move under the mouse.
    void FillKinds(StackPanel panel, Game g, Action changed, string fresh)
    {
        panel.Children.Clear();
        panel.Children.Add(new TextBlock { Text = Words.Of("ระบบการนับ", "COUNTING"), FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Brush("#8F939F"), Margin = new Thickness(0, 0, 0, 3) });
        foreach (string k in new[] { "Death", "Time", "Day" })
        {
            string kind = k;
            bool works = kind == "Death", on = works && Counted(g);
            var line = new Grid { Height = 32, Background = Brushes.Transparent };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(74) });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
            line.Children.Add(new TextBlock { Text = kind, FontSize = 13, VerticalAlignment = VerticalAlignment.Center, Foreground = Theme.Brush(works ? "#F3F6F4" : "#8F939F") });
            FrameworkElement slot;
            if (on)
            {
                slot = DeathBadge(g);
                if (fresh == kind) // it just loaded: it comes in softly
                    slot.BeginAnimation(UIElement.OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(250)));
                var x = new Button { Style = (Style)win.FindResource("Icon"), Width = 24, Height = 24, Margin = new Thickness(6, 0, 0, 0),
                    ToolTip = Words.Of("เอาออก (ยอดเดิมยังเก็บไว้)", "Remove (its counts are kept)"),
                    Content = Trash("#FF8A7A", 12) };
                System.Windows.Automation.AutomationProperties.SetName(x, Words.Of("เอา " + kind + " ออก", "Remove " + kind));
                x.Click += delegate
                {
                    var b = store.Find(g.Base);
                    if (b.Counters.Remove("death")) { allowed.Remove(b.Id); Save(); changed(); } // an open game stops counting too
                    FillKinds(panel, g, changed, "");
                };
                Grid.SetColumn(x, 2); line.Children.Add(x);
            }
            else if (!works) // Time and Day are not made yet
            {
                var soon = new Grid { Height = 24, Width = 74, VerticalAlignment = VerticalAlignment.Center };
                soon.Children.Add(new System.Windows.Shapes.Rectangle { RadiusX = 5, RadiusY = 5, Stroke = Theme.Brush("#33FFFFFF"), StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 3, 2.5 }, SnapsToDevicePixels = true });
                soon.Children.Add(new TextBlock { Text = Words.Of("เร็วๆ นี้", "Coming soon"), FontSize = 10.5, Foreground = Theme.Brush("#8F939F"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
                slot = soon;
            }
            else
            {
                var dash = new System.Windows.Shapes.Rectangle { RadiusX = 5, RadiusY = 5, Stroke = Theme.Brush("#59FFFFFF"), StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 3, 2.5 }, Fill = Theme.Brush("#08FFFFFF"), SnapsToDevicePixels = true };
                var cross = new System.Windows.Shapes.Path { Data = Geometry.Parse("M5,0 V10 M0,5 H10"), Stroke = Theme.Brush("#8CFFFFFF"), StrokeThickness = 1.5, Width = 10, Height = 10, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                var inside = new Grid { Height = 24, Width = 74, ClipToBounds = true };
                inside.Children.Add(dash); inside.Children.Add(cross);
                var plus = new Button { Content = inside, Style = (Style)win.FindResource("Pick"), IsEnabled = works, VerticalAlignment = VerticalAlignment.Center, Cursor = works ? Cursors.Hand : null,
                    ToolTip = works ? Words.Of("เพิ่ม " + kind, "Add " + kind) : Words.Of("เร็วๆ นี้", "Coming soon") };
                ToolTipService.SetShowOnDisabled(plus, true);
                System.Windows.Automation.AutomationProperties.SetName(plus, Words.Of("เพิ่ม " + kind, "Add " + kind));
                if (!works) plus.Opacity = 0.45;
                plus.MouseEnter += delegate { if (plus.IsEnabled) { dash.Stroke = Theme.Brush("#A6FFFFFF"); cross.Stroke = Theme.Brush("#F3F6F4"); } };
                plus.MouseLeave += delegate { dash.Stroke = Theme.Brush("#59FFFFFF"); cross.Stroke = Theme.Brush("#8CFFFFFF"); };
                plus.Click += delegate { LoadKind(plus, inside, cross, delegate { var b = store.Find(g.Base); if (!b.Counters.Contains("death")) { b.Counters.Add("death"); Save(); changed(); } FillKinds(panel, g, changed, kind); }); };
                slot = plus;
            }
            Grid.SetColumn(slot, 1); line.Children.Add(slot);
            panel.Children.Add(line);
        }
        // the resets live here, under the kinds: today only is amber, all counts is red. A click closes the menu, then asks.
        panel.Children.Add(new Border { Height = 1, Background = Theme.Brush("#3DFFFFFF"), Margin = new Thickness(0, 6, 4, 4) });
        Func<string, string, bool, Action, Button> reset = (text, color, can, run) =>
        {
            var b = new Button { Style = (Style)win.FindResource("Icon"), Width = double.NaN, Height = 28, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(6, 0, 6, 0), Margin = new Thickness(-6, 0, 4, 0), IsEnabled = can, Opacity = can ? 1 : 0.4, Cursor = can ? Cursors.Hand : null,
                Content = new TextBlock { Text = text, FontSize = 13, Foreground = Theme.Brush(color) } };
            System.Windows.Automation.AutomationProperties.SetName(b, text);
            b.Click += delegate
            {
                DependencyObject d = b;
                while (d != null && !(d is ContextMenu)) d = VisualTreeHelper.GetParent(d) ?? LogicalTreeHelper.GetParent(d);
                if (d != null) ((ContextMenu)d).IsOpen = false;
                win.Dispatcher.BeginInvoke(run);
            };
            panel.Children.Add(b);
            return b;
        };
        reset(Words.Of("รีเซ็ตยอดวันนี้", "Reset today's count"), "#F3F6F4", g.TodayCount() > 0, () => ResetToday(g));
        reset(Words.Of("รีเซ็ตยอดทั้งหมด", "Reset all counts"), "#FF6B6B", g.Total > 0 || g.TodayCount() > 0, () => ResetAll(g));
    }
    // The bin of every "remove" button, the same as the one on the Card
    System.Windows.Shapes.Path Trash(string color, double size)
    {
        return new System.Windows.Shapes.Path { Style = (Style)win.FindResource("Stroke"), Stroke = Theme.Brush(color), StrokeThickness = 1.4, Stretch = Stretch.Uniform, Width = size, Height = size * 15 / 14,
            Data = Geometry.Parse("M1,3.5 H13 M5,3.5 V1 H9 V3.5 M2.5,3.5 L3.5,14 H10.5 L11.5,3.5 M5.5,6.5 V11 M8.5,6.5 V11") };
    }
    // The badge of Death Count, like the one in the list: a skull and the real number. One size for every number.
    Border DeathBadge(Game g)
    {
        var inside = new Grid();
        inside.Children.Add(new System.Windows.Shapes.Path { Data = (Geometry)win.FindResource("Skull"), Fill = Theme.Brush("#F3F6F4"), Stretch = Stretch.Uniform, Width = 13, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center });
        inside.Children.Add(new TextBlock { Text = g.Total.ToString(CultureInfo.InvariantCulture), FontSize = 13.5, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center });
        var box = new Border { Child = inside, Width = 74, Height = 24, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1), BorderBrush = Theme.Brush("#33FFFFFF"), Background = Theme.Brush("#0DFFFFFF"), VerticalAlignment = VerticalAlignment.Center };
        System.Windows.Automation.AutomationProperties.SetName(box, string.Format(Words.Of("ตาย {0} ครั้ง", "{0} deaths"), g.Total));
        return box;
    }
    // Loading, inside the dashed box itself: a bar fills it while a small ring turns, then the badge takes its place.
    void LoadKind(Button plus, Grid inside, UIElement cross, Action done, int ms = 900)
    {
        plus.IsEnabled = false; plus.Opacity = 1;
        // no time of its own: when the work is done, it is done (a pack download ends when its files are here)
        if (ms <= 0) { win.Dispatcher.BeginInvoke(done); return; }
        cross.Visibility = Visibility.Collapsed;
        var bar = new Border { HorizontalAlignment = HorizontalAlignment.Left, Width = 0, Background = Theme.Brush("#2EFFFFFF"), CornerRadius = new CornerRadius(5, 0, 0, 5) };
        inside.Children.Insert(1, bar);
        var turn = new RotateTransform();
        var ring = new System.Windows.Shapes.Path { Data = Geometry.Parse("M6,1 A5,5 0 1 1 1,6"), Stroke = Theme.Brush("#F3F6F4"), StrokeThickness = 1.6, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            Width = 12, Height = 12, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, RenderTransform = turn, RenderTransformOrigin = new Point(0.5, 0.5) };
        inside.Children.Add(ring);
        var time = TimeSpan.FromMilliseconds(ms);
        bar.BeginAnimation(FrameworkElement.WidthProperty, new System.Windows.Media.Animation.DoubleAnimation(0, inside.ActualWidth > 0 ? inside.ActualWidth : 74, time) { EasingFunction = new System.Windows.Media.Animation.QuadraticEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseInOut } });
        turn.BeginAnimation(RotateTransform.AngleProperty, new System.Windows.Media.Animation.DoubleAnimation(0, 360, TimeSpan.FromMilliseconds(700)) { RepeatBehavior = System.Windows.Media.Animation.RepeatBehavior.Forever });
        var end = new DispatcherTimer { Interval = time + TimeSpan.FromMilliseconds(120) };
        end.Tick += delegate { end.Stop(); done(); };
        end.Start();
    }
    // A theme download: the whole row of the game is a progress bar. The empty track shows at once over the whole row,
    // the fill grows from the left, and the % sits at the right end. ms: the least time it shows; it is full only when the work is done.
    const int PackTime = 100; // the least time the bar shows (0.1 s), when every picture is here already
    class PackWork { public double At, Shown; public bool Done; } // At: how far the work is, Shown: how far the bar is
    readonly Dictionary<string, PackWork> getting = new Dictionary<string, PackWork>(); // the downloads that run now, by game id
    PackWork StartPack(string id)
    {
        var w = getting[id] = new PackWork();
        new Thread(delegate ()
        {
            try
            {
                var g = GameInfo.Of(id);
                if (g != null) GameArt.Fetch(g);
                if (id == Heads.Game) { w.At = 0.1; Heads.Fetch(p => w.At = 0.1 + 0.9 * p); }
            }
            catch (Exception) { } // the game opens without its pictures
            win.Dispatcher.BeginInvoke(new Action(delegate { w.Done = true; }));
        }) { IsBackground = true }.Start();
        return w;
    }
    // The list was filled again while a game downloads: its new row goes on with the same bar.
    void KeepLoading(Button row, Grid line, Grid pack, string id)
    {
        if (getting.ContainsKey(id)) row.Loaded += delegate { if (row.IsEnabled && getting.ContainsKey(id)) RowLoad(row, line, pack, id, null, PackTime); };
    }
    // done: null for a row that only shows a download that runs already
    void RowLoad(Button row, Grid line, Grid pack, string id, Action done, int ms)
    {
        PackWork work;
        if (!getting.TryGetValue(id, out work)) work = StartPack(id); else done = null;
        row.IsEnabled = false; row.Opacity = 1;
        row.Background = Brushes.Transparent; // the bar is the colour now, not the band of the mouse
        if (pack != null && Grid.GetColumn(pack) == 2) pack.Visibility = Visibility.Hidden; // the download box at the right: the % takes its place
        double dy = Math.Max(0, (row.ActualHeight - line.ActualHeight) / 2), pl = row.Padding.Left, pr = row.Padding.Right;
        double full = row.ActualWidth > 0 ? row.ActualWidth : 300;
        int span = Math.Max(1, line.ColumnDefinitions.Count);
        var track = new Border { IsHitTestVisible = false, Margin = new Thickness(-pl, -dy, -pr, -dy), CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1),
            BorderBrush = Theme.Brush("#408FD3E6"), Background = Theme.Brush("#0F8FD3E6") };
        var fill = new Border { HorizontalAlignment = HorizontalAlignment.Left, Width = 0, IsHitTestVisible = false, Margin = new Thickness(-pl, -dy, -full, -dy),
            CornerRadius = new CornerRadius(5), Background = Theme.Brush("#3D8FD3E6") };
        var pct = new TextBlock { Text = "0%", Width = 40, TextAlignment = TextAlignment.Right, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = Theme.Brush("#8FD3E6"),
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 0), IsHitTestVisible = false };
        foreach (var b in new FrameworkElement[] { track, fill }) { Grid.SetColumnSpan(b, span); Panel.SetZIndex(b, -1); }
        Grid.SetColumn(pct, span - 1);
        line.Children.Insert(0, fill); line.Children.Insert(0, track); line.Children.Add(pct);
        double time = Math.Max(100, ms);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(15) };
        tick.Tick += delegate
        {
            // the row that started it moves the bar; it keeps moving a little inside a step, and never goes back
            if (done != null) work.Shown = work.Done ? Math.Min(clock.ElapsedMilliseconds / time, Math.Min(1, work.Shown + 0.15)) : work.Shown + Math.Max(0, Math.Min(0.95, work.At + 0.2) - work.Shown) * 0.03;
            double f = work.Shown;
            fill.Width = full * f; pct.Text = (int)Math.Round(f * 100) + "%";
            if (f < 1) return;
            tick.Stop();
            if (done == null) return;
            var end = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) }; // a short look at the full bar
            end.Tick += delegate { end.Stop(); getting.Remove(id); GameArt.Forget(); ServeLogos(); done(); };
            end.Start();
        };
        tick.Start();
    }
    // After the kinds changed: the list, the banners and the page show it.
    void AfterKinds()
    {
        FillList();
        if (page == pageMain && !Counted(store.Current)) Go(pageHome); else Refresh(); // its page counts nothing now
    }
    // The games that Death Count can add: the same groups and order as the list; the ones already in it are dim.
    void FillAdd()
    {
        var list = F<StackPanel>("AddList");
        list.Children.Clear();
        string q = addSearch.Text.Trim();
        Show(F<TextBlock>("AddHint"), addSearch.Text == "");
        foreach (bool group in new[] { true, false })
        {
            var games = Sorted(store.Games.Where(g => OnComputer(g) == group && !g.IsDlc && (Matches(g.Name, q) || g.Auto && Matches(Store.BuiltIn[g.Id], q)))).ToList();
            if (games.Count == 0) continue;
            list.Children.Add(new TextBlock { Text = GroupName(group) + " (" + games.Count + ")",
                FontSize = 13, Foreground = Theme.Brush("#B0B3BD"), Margin = new Thickness(8, 6, 0, 4) });
            foreach (var g in games) list.Children.Add(AddRow(g));
        }
        if (list.Children.Count == 0) list.Children.Add(new TextBlock { Text = Words.Of("ไม่มีเกมชื่อนี้", "No game with this name"), Foreground = Theme.Brush("#B0B3BD"), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 40, 0, 0) });
    }
    Button AddRow(Game g)
    {
        bool ready = Ready(g), added = Counted(g) && ready, here = !g.Auto || installed.Contains(g.Id);
        var line = new Grid();
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(42) });
        line.ColumnDefinitions.Add(new ColumnDefinition());
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var tile = (FrameworkElement)Tile(g);
        tile.VerticalAlignment = VerticalAlignment.Center;
        if (!here) tile.Opacity = 0.45;
        line.Children.Add(tile);
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };
        var name = new TextBlock { Text = g.Name, TextTrimming = TextTrimming.CharacterEllipsis, FontSize = 14.5, FontWeight = FontWeights.Normal };
        text.Children.Add(name);
        TextBlock note = null;
        if (!here) { name.Foreground = Theme.Brush("#B0B3BD"); note = new TextBlock { Text = NotHere(), FontSize = 12, FontWeight = FontWeights.Normal, Foreground = Theme.Brush("#8F939F") }; text.Children.Add(note); }
        else if (!ready) NotReady(tile, name, text, false);
        Grid.SetColumn(text, 1);
        line.Children.Add(text);
        if (added)
        {
            var mark = new TextBlock { Text = Words.Of("✓ เพิ่มแล้ว", "✓ Added"), FontSize = 12, FontWeight = FontWeights.Normal, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(mark, 2);
            line.Children.Add(mark);
        }
        UIElement icon = null;
        var b = new Button { Content = line, Height = 44, Padding = new Thickness(8, 0, 8, 0), HorizontalContentAlignment = HorizontalAlignment.Stretch, Background = Brushes.Transparent, IsEnabled = !added };
        Grid pack = null;
        if (!ready && here) { pack = PackBox(b, out icon); Grid.SetColumn(pack, 2); line.Children.Add(pack); }
        else if (!ready) { pack = HoverPack(b, tile, note, out icon); line.Children.Add(pack); } // over the logo, column 0
        b.Resources["Radius"] = new CornerRadius(5);
        bool cover = !ready && !here; // the cover paints this row itself
        b.MouseEnter += delegate { if (!cover) b.Background = Theme.Brush("#3D4658"); };
        b.MouseLeave += delegate { if (!cover) b.Background = Brushes.Transparent; };
        System.Windows.Automation.AutomationProperties.SetName(b, g.Name + (added ? Words.Of(" เพิ่มแล้ว", ", added") : ""));
        if (g.Name.Length > 24) b.ToolTip = g.Name;
        if (pack != null)
        {
            System.Windows.Automation.AutomationProperties.SetHelpText(b, Words.Of("ยังไม่ได้โหลด กดเพื่อโหลดแล้วเพิ่ม", "Not downloaded, press to download and add"));
            b.Click += delegate { RowLoad(b, line, pack, g.Base, delegate { GetPack(g); FillList(); AddDeath(g, true); }, PackTime); };
            KeepLoading(b, line, pack, g.Base);
        }
        else b.Click += delegate { AddDeath(g, true); };
        return b;
    }
    Game Chosen { get { return !AtHome || Counts(store.Current.Base) ? store.Current : null; } } // the game of the banner and the hotkeys; a game that counts by itself stays
    void LookForGames()
    {
        var seen = new Dictionary<string, string>(store.Seen);
        ThreadPool.QueueUserWorkItem(delegate // a drive that sleeps can take seconds
        {
            var found = Library.Find(seen);
            win.Dispatcher.BeginInvoke(new Action(delegate { if (found.SetEquals(installed)) return; installed = found; FillList(); Refresh(); }));
        });
    }
    // The banners of all games, for the time when no game is chosen: the games on this computer, then the user's own, then the rest.
    void FillHome()
    {
        var list = F<StackPanel>("HomeList");
        list.Children.Clear();
        var old = new Dictionary<string, Banner>(homes);
        homes.Clear();
        int n = 0;
        foreach (var game in Sorted(store.Games.Where(x => !x.IsDlc && Counted(x) && Ready(x)))) // the same order as the list (the sort button)
        {
            var g = game;
            Banner b;
            if (!old.TryGetValue(g.Id, out b)) { b = new Banner(Res("Banner.xaml")); b.Move.Visibility = Visibility.Collapsed; }
            else ((Grid)b.Root.Parent).Children.Remove(b.Root);
            homes[g.Id] = b;
            bool here = !g.Auto || installed.Contains(g.Id);
            b.Root.Opacity = here ? 1 : 0.5;
            var box = new Grid();
            box.Children.Add(b.Root);
            if (!here) box.Children.Add(new Border { Background = Theme.Brush("#E617181D"), CornerRadius = new CornerRadius(3), Padding = new Thickness(7, 1, 7, 2), Margin = new Thickness(0, 4, 36, 0), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
                Child = new TextBlock { Text = NotHere(), FontSize = 12, FontWeight = FontWeights.Normal } });
            // an x at the top right, while the mouse is on the banner: takes the game out of Death Count (its counts are kept)
            var x = new Button { Width = 26, Height = 26, Margin = new Thickness(0, 3, 4, 0), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Visibility = Visibility.Hidden,
                Background = Theme.Brush("#E617181D"), ToolTip = Words.Of("เอาออกจาก Death Count", "Remove from Death Count"),
                Content = Trash("#F3F6F4", 13) };
            System.Windows.Automation.AutomationProperties.SetName(x, Words.Of("เอา ", "Remove ") + g.Name + Words.Of(" ออกจาก Death Count", " from Death Count"));
            box.Children.Add(x);
            var pick = new Button { Content = box, Style = (Style)win.FindResource("Pick"), Margin = new Thickness(0, 0, 0, 10) };
            // no question: the banner shrinks to nothing, then the game leaves (its counts are kept)
            x.Click += (s, e) => { e.Handled = true; Collapse(pick, delegate { RemoveDeath(g); }); };
            Action sync = delegate { x.Visibility = pick.IsMouseOver || pick.IsKeyboardFocusWithin ? Visibility.Visible : Visibility.Hidden; };
            pick.MouseEnter += delegate { sync(); }; pick.MouseLeave += delegate { sync(); };
            pick.IsKeyboardFocusWithinChanged += delegate { sync(); };
            System.Windows.Automation.AutomationProperties.SetName(pick, Words.Of("แบนเนอร์ ", "Banner of ") + g.Name);
            pick.ContextMenu = MenuOf(g);
            pick.Click += delegate { Pick(g); };
            list.Children.Add(pick);
            n++;
        }
        // the slot that adds a game, after the banners
        var slot = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        slot.Children.Add(new System.Windows.Shapes.Path { Style = (Style)win.FindResource("Stroke"), Data = Geometry.Parse("M8,3 V13 M3,8 H13"), Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center });
        slot.Children.Add(new TextBlock { Text = Words.Of("เพิ่มเกม", "Add game"), FontSize = 15, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        var add = new Button { Content = slot, Height = 56, Margin = new Thickness(0, 0, 0, 12), Background = Brushes.Transparent, BorderThickness = new Thickness(1.5) };
        add.SetResourceReference(Control.BorderBrushProperty, "Rim");
        System.Windows.Automation.AutomationProperties.SetName(add, Words.Of("เพิ่มเกมใน Death Count", "Add a game to Death Count"));
        add.Click += delegate { OpenAdd(); };
        list.Children.Add(add);
        kindGames = n; ShowKindGames();
    }
    static string NotHere() { return Words.Of("ไม่ได้ลงเกมในเครื่อง", "Not Installed"); } // the game itself; "download" is for its pack
    void Pick(Game g)
    {
        var row = Keyboard.FocusedElement as Button;
        bool keys = row != null && rows.ContainsKey(row) && InputManager.Current.MostRecentInputDevice is KeyboardDevice;
        CommitCount(); // a number that was typed belongs to the game before
        if (page == pageMain && store.CurrentId == g.Id) { Go(pageHome, true); return; } // a click on the chosen game again lets it go
        // from one game to another: the card slides up or down, the way the list goes
        var old = page == pageMain && win.IsLoaded ? Snap(pageMain) : null;
        bool down = old != null && Below(g, store.Current);
        store.CurrentId = g.Id; Save(); Go(pageMain);
        if (old != null) SlideV(old, down);
        if (keys) row.Focus(); // so the arrow keys go on from here
    }
    // Is game a under game b in the list? By their rows; a row that is not there (a closed group) goes by the order of the list.
    bool Below(Game a, Game b)
    {
        double ya, yb;
        if (RowY(a, out ya) && RowY(b, out yb)) return ya > yb;
        var order = Sorted(store.Games.Where(x => !x.IsDlc)).ToList();
        int ia = order.FindIndex(x => x.Id == a.Base), ib = order.FindIndex(x => x.Id == b.Base);
        if (ia != ib) return ia > ib;
        return a.IsDlc && (!b.IsDlc || string.CompareOrdinal(a.Released, b.Released) > 0); // DLC under their game
    }
    bool RowY(Game g, out double y)
    {
        y = 0;
        foreach (var r in rows.Keys) if (r.Tag == g && r.IsVisible) { y = r.TranslatePoint(new Point(), gameList).Y; return true; }
        return false;
    }
    // A still picture of a page, to slide away while the page shows the next game
    static Image Snap(FrameworkElement el)
    {
        double w = el.ActualWidth, h = el.ActualHeight;
        if (w < 1 || h < 1) return null;
        var dpi = VisualTreeHelper.GetDpi(el);
        var bmp = new RenderTargetBitmap((int)Math.Ceiling(w * dpi.DpiScaleX), (int)Math.Ceiling(h * dpi.DpiScaleY), dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
            dc.DrawRectangle(new VisualBrush(el) { Stretch = Stretch.Fill, ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new Rect(0, 0, w, h) }, null, new Rect(0, 0, w, h));
        bmp.Render(dv); bmp.Freeze();
        return new Image { Source = bmp, Width = w, Height = h, Stretch = Stretch.Fill, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = el.Margin };
    }
    // down: the new game is lower in the list, so it comes up from below and the old one leaves at the top (up: the other way)
    void SlideV(Image old, bool down)
    {
        var host = pageMain.Parent as Panel; if (host == null) return;
        double h = card.ActualHeight > 0 ? card.ActualHeight : 484, d = down ? h : -h;
        host.Children.Insert(host.Children.IndexOf(pageMain) + 1, old); // over the page, under the title bar
        var ease = new System.Windows.Media.Animation.CubicEase { EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut };
        var time = TimeSpan.FromMilliseconds(260);
        var tin = new TranslateTransform(0, d); pageMain.RenderTransform = tin;
        tin.BeginAnimation(TranslateTransform.YProperty, new System.Windows.Media.Animation.DoubleAnimation(d, 0, time) { EasingFunction = ease });
        var tout = new TranslateTransform(); old.RenderTransform = tout;
        var a = new System.Windows.Media.Animation.DoubleAnimation(0, -d, time) { EasingFunction = ease };
        a.Completed += delegate { host.Children.Remove(old); if (pageMain.RenderTransform == tin) pageMain.RenderTransform = null; };
        tout.BeginAnimation(TranslateTransform.YProperty, a);
    }
    void Edit(Game g, string newName)
    {
        editing = g;
        F<Button>("EditSave").Content = g == null ? Words.Of("สร้างและเริ่มนับ", "Create and start") : Words.Of("บันทึก", "Save");
        F<TextBlock>("EditCount").Text = (g == null ? 0 : g.Total).ToString(CultureInfo.InvariantCulture);
        Show(F<Button>("EditDelete"), g != null && !g.Auto);
        Show(F<StackPanel>("EditLook"), g == null || !g.Auto); Show(F<TextBlock>("EditReal"), g != null && g.Auto); // a built-in game keeps its own look
        if (g != null && g.Auto) F<TextBlock>("EditReal").Text = Words.Of("ชื่อเดิม: ", "Original name: ") + Store.BuiltIn[g.Id] + Words.Of("\nเว้นว่างแล้วกดบันทึกเพื่อใช้ชื่อเดิม", "\nLeave the box empty to use it again");
        editName.Text = g == null ? newName : g.Name;
        // a new game starts with the next colour, so games look different without any choice
        int c = g == null ? store.Games.Count(x => !x.Auto) % Theme.Colors.Length : Array.IndexOf(Theme.Colors, g.Color);
        swatches[Math.Max(0, c)].IsChecked = true;
        Go(pageEdit);
        editName.Focus(); editName.SelectAll();
    }
    string EditColor { get { var b = swatches.FirstOrDefault(x => x.IsChecked == true); return b == null ? Theme.Colors[0] : (string)b.Tag; } }
    void SaveEdit()
    {
        string n = editName.Text.Trim();
        if (editing != null && editing.Auto)
        {
            editing.Nick = n == Store.BuiltIn[editing.Id] ? "" : n;
            editing.Name = editing.Nick == "" ? Store.BuiltIn[editing.Id] : n;
            Save(); FillList(); Go(below, true); return;
        }
        if (n == "") { Say(Words.Of("พิมพ์ชื่อเกมก่อน", "Type the name of the game first")); editName.Focus(); return; }
        if (editing == null) { var g = new Game { Name = n, Color = EditColor }; g.Counters.Add("death"); store.Games.Add(g); closedGroups.Remove(true); search.Text = ""; FillList(); Pick(g); return; }
        editing.Name = n; editing.Color = EditColor;
        Save(); FillList(); Go(below, true);
    }
    void Delete(Game g)
    {
        if (!Ask(Words.Of("ลบเกม", "Delete game"), string.Format(Words.Of("ลบ \"{0}\" และยอด {1} ครั้งใช่ไหม?", "Delete \"{0}\" and its count of {1}?"), g.Name, g.Total), Words.Of("ลบ", "Delete"))) return;
        bool shown = store.CurrentId == g.Id;
        store.Games.Remove(g);
        if (shown) store.CurrentId = Store.SilksongId;
        Save(); FillList();
        if (shown) Go(pageHome, true); else if (page == pageEdit && editing == g) Go(below, true); else Refresh();
    }
    void ResetToday(Game g)
    {
        if (!Ask(Words.Of("รีเซ็ตยอดวันนี้", "Reset today"), string.Format(Words.Of("เริ่มยอดวันนี้ของ \"{0}\" ใหม่จาก 0 ใช่ไหม?\nยอดทั้งหมด {1} ครั้งยังอยู่เหมือนเดิม", "Set today's count of \"{0}\" to 0?\nThe total of {1} stays the same."), g.Name, g.Total), Words.Of("รีเซ็ต", "Reset"))) return;
        g.Days[Game.DayKey] = 0;
        Save(); Refresh();
    }
    void ResetAll(Game g)
    {
        if (!Ask(Words.Of("รีเซ็ตยอดทั้งหมด", "Reset all"), string.Format(Words.Of("รีเซ็ต \"{0}\" เป็น 0 ใช่ไหม?\nยอดทั้งหมด {1} ครั้งและยอดวันนี้จะหายไป", "Reset \"{0}\" to 0?\nThe total of {1} and today's count will be gone."), g.Name, g.Total), Words.Of("รีเซ็ต", "Reset"))) return;
        g.Total = 0; g.Days.Clear();
        Save(); Refresh();
    }
    // The menu of the right mouse button, on the rows of the list and the banners of the home page.
    // A right click on the number box of a row: only the kinds of counting, the box itself, nothing else.
    ContextMenu CountMenu(Game g)
    {
        var kinds = new StackPanel();
        var menu = new ContextMenu { Style = (Style)win.FindResource("MenuKinds"), Tag = kinds };
        bool dirty = false;
        Action changed = delegate { if (menu.IsOpen) dirty = true; else AfterKinds(); };
        menu.Opened += delegate { FillKinds(kinds, g, changed, ""); };
        menu.Closed += delegate { if (dirty) { dirty = false; win.Dispatcher.BeginInvoke(new Action(AfterKinds)); } };
        return menu;
    }
    // Left click on the number box: the real boxes of every kind of counting, one under the other, to switch the one it shows.
    // The one in use has a blue line. The ones that are not made yet say Soon and cannot be chosen.
    ContextMenu SwitchMenu(Game g)
    {
        var list = new StackPanel();
        // a tick at the left of the one in use; the boxes still stand right under the box of the row
        var menu = new ContextMenu { Style = (Style)win.FindResource("MenuBare"), Tag = list, HorizontalOffset = -27 };
        TextBlock live = null;
        foreach (var k in new[] { "death", "time", "day" })
        {
            bool works = k == "death", on = works && Counted(g);
            System.Windows.Shapes.Path icon;
            if (works) icon = new System.Windows.Shapes.Path { Data = (Geometry)win.FindResource("Skull"), Fill = Theme.Brush("#F3F6F4"), Stretch = Stretch.Uniform, Width = 13, Height = 13 };
            else icon = new System.Windows.Shapes.Path { Style = (Style)win.FindResource("Stroke"), Stroke = Theme.Brush("#B0B3BD"), StrokeThickness = 1.6, Stretch = Stretch.Uniform, Width = 13, Height = 13,
                Data = Geometry.Parse(k == "time" ? "M11,1 A10,10 0 1 1 10.99,1 M11,6 V11 L15,13" : "M2,5 H20 V20 H2 Z M2,10 H20 M7,1 V6 M15,1 V6") };
            icon.HorizontalAlignment = HorizontalAlignment.Left; icon.VerticalAlignment = VerticalAlignment.Center;
            var right = new TextBlock { Text = works ? g.Total.ToString(CultureInfo.InvariantCulture) : "Soon", HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
                FontSize = works ? 13.5 : 11.5, FontWeight = works ? FontWeights.SemiBold : FontWeights.Normal, Foreground = Theme.Brush(works ? "#F3F6F4" : "#8F939F") };
            if (works) live = right;
            var inside = new Grid(); inside.Children.Add(icon); inside.Children.Add(right);
            string title = k == "death" ? "Death Count" : k == "time" ? "Playtime" : "Day Count";
            var badge = new Border { Child = inside, Width = 74, Height = 24, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1),
                BorderBrush = Theme.Brush("#33FFFFFF"), Background = Theme.Brush("#0DFFFFFF"), Opacity = works ? 1 : 0.75 };
            var tick = new System.Windows.Shapes.Path { Data = Geometry.Parse("M1,5.5 L4.5,9 L11,1.5"), Stroke = Theme.Brush("#8FD3E6"), StrokeThickness = 1.8, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round, Width = 12, Height = 11, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Visibility = on ? Visibility.Visible : Visibility.Hidden };
            var row = new Grid { Margin = new Thickness(0, 2, 0, 2), Background = Brushes.Transparent };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(tick); Grid.SetColumn(badge, 1); row.Children.Add(badge);
            System.Windows.Automation.AutomationProperties.SetName(row, (on ? "✓ " : "") + title);
            if (works)
            {
                row.Cursor = Cursors.Hand;
                row.MouseEnter += delegate { badge.BorderBrush = Theme.Brush("#59FFFFFF"); };
                row.MouseLeave += delegate { badge.BorderBrush = Theme.Brush("#33FFFFFF"); };
                row.MouseLeftButtonUp += delegate { menu.IsOpen = false; }; // Death Count is the only one now, and it is the one shown
            }
            list.Children.Add(row);
        }
        // the number follows the real count while the menu is open
        var keep = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        keep.Tick += delegate { live.Text = g.Total.ToString(CultureInfo.InvariantCulture); };
        menu.Opened += delegate { keep.Start(); };
        menu.Closed += delegate { keep.Stop(); };
        return menu;
    }
    // a line icon for the buttons of the menus
    System.Windows.Shapes.Path LineIcon(string data, string color)
    {
        return new System.Windows.Shapes.Path { Data = Geometry.Parse(data), Stroke = Theme.Brush(color), StrokeThickness = 1.6, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round,
            Stretch = Stretch.Uniform, Width = 13, Height = 13, VerticalAlignment = VerticalAlignment.Center };
    }
    // Right click on the number box: managing the counting it shows, as buttons with an icon and a word:
    // Reset Today, Reset All, Remove (red; the counts are kept).
    ContextMenu ManageMenu(Game g)
    {
        var list = new StackPanel { Width = 170 };
        var menu = new ContextMenu { Style = (Style)win.FindResource("MenuBare"), Tag = list };
        Func<UIElement, string, string, Action, Button> add = (icon, text, color, run) =>
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            ((FrameworkElement)icon).Margin = new Thickness(0, 0, 9, 0);
            row.Children.Add(icon);
            row.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center });
            var b = new Button { Content = row, Style = (Style)win.FindResource("MenuBtn"), Foreground = Theme.Brush(color) };
            System.Windows.Automation.AutomationProperties.SetName(b, text);
            b.Click += delegate { menu.IsOpen = false; win.Dispatcher.BeginInvoke(run); }; // after the menu is closed
            list.Children.Add(b);
            return b;
        };
        var today = add(LineIcon("M1,4 V10 H7 M3.51,15 A9,9 0 1 0 5.64,5.64 L1,10", "#F3F6F4"), Words.Of("รีเซ็ตวันนี้", "Reset Today"), "#F3F6F4", () => ResetToday(g));
        var all = add(LineIcon("M1,4 V10 H7 M23,20 V14 H17 M20.49,9 A9,9 0 0 0 5.64,5.64 L1,10 M23,14 L18.36,18.36 A9,9 0 0 1 3.51,15", "#F3F6F4"), Words.Of("รีเซ็ตทั้งหมด", "Reset All"), "#F3F6F4", () => ResetAll(g));
        var gone = add(Trash("#FF6B6B", 13), Words.Of("เอาออก", "Remove"), "#FF6B6B", () => RemoveDeath(g));
        gone.BorderBrush = Theme.Brush("#4DFF6B6B");
        menu.Opened += delegate { today.IsEnabled = g.TodayCount() > 0; all.IsEnabled = g.Total > 0 || g.TodayCount() > 0; };
        return menu;
    }
    // withKinds: the "Counting" item that opens the kinds at the side (the banners). The rows leave it to their number box.
    ContextMenu MenuOf(Game g, bool withKinds = true)
    {
        var menu = new ContextMenu { Style = (Style)win.FindResource("Menu") };
        Func<string, Action, MenuItem> add = (text, run) =>
        {
            var item = new MenuItem { Header = text, Style = (Style)win.FindResource("MenuRow") };
            item.Click += delegate { win.Dispatcher.BeginInvoke(run); }; // after the menu is closed
            menu.Items.Add(item);
            return item;
        };
        Action line = () => menu.Items.Add(new Separator { Style = (Style)win.FindResource("MenuLine") });
        MenuItem counting = null; Action shut = delegate { };
        // the order: Rename, Counting (the resets are inside its box), then Remove download or Delete game
        add(g.Auto ? Words.Of("เปลี่ยนชื่อ", "Rename") : Words.Of("เปลี่ยนชื่อหรือสี", "Change name or colour"), () => Edit(g, ""));
        if (withKinds) {
        // "Counting": hold the mouse on it and the box of the kinds opens at the right side of the menu, like a submenu
        // The box is its own popup at the side of the "Counting" row, like a real submenu. (It was a part of the menu before:
        // the menu grew when it opened, and near the bottom of the screen the whole menu jumped up.)
        var kinds = new StackPanel();
        var side = new Border { Child = kinds, Background = Theme.Brush("#2A2D36"), BorderBrush = Theme.Brush("#565B69"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5),
            Padding = new Thickness(10, 6, 6, 8), Margin = new Thickness(0, 0, 10, 10),
            Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 10, ShadowDepth = 2, Opacity = 0.45 } };
        bool dirty = false;
        Action changed = delegate { if (menu.IsOpen) dirty = true; else AfterKinds(); };
        var head = new DockPanel { MinWidth = 162 };
        var arrow = new System.Windows.Shapes.Path { Data = Geometry.Parse("M0,0 L4,4 L0,8"), Stroke = Theme.Brush("#B0B3BD"), StrokeThickness = 1.5, Width = 5, Height = 9, VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(arrow, Dock.Right); head.Children.Add(arrow);
        head.Children.Add(new TextBlock { Text = Words.Of("ระบบการนับ", "Counting"), VerticalAlignment = VerticalAlignment.Center });
        counting = new MenuItem { Header = head, Style = (Style)win.FindResource("MenuRow"), StaysOpenOnClick = true };
        var row = counting;
        // inside the row, so the menu keeps the mouse for it as for a submenu
        var pop = new System.Windows.Controls.Primitives.Popup { Child = side, AllowsTransparency = true, PlacementTarget = counting, StaysOpen = true,
            Placement = System.Windows.Controls.Primitives.PlacementMode.Custom, PopupAnimation = System.Windows.Controls.Primitives.PopupAnimation.None };
        // where it goes: at the right, its top at the top of the row (down); if the screen ends, its bottom at the bottom of the row (up);
        // if there is no room at the right, the same at the left. The first one that fits on the screen wins.
        pop.CustomPopupPlacementCallback = (size, target, offset) =>
        {
            var src = PresentationSource.FromVisual(row);
            double k = src != null && src.CompositionTarget != null ? src.CompositionTarget.TransformToDevice.M11 : 1;
            double gap = 9 * k, up = 7 * k, shadow = 10 * k; // 5 = the padding and line of the menu, 4 = the space between
            double right = target.Width + gap, left = -(size.Width - shadow) - gap;
            double down = -up, upY = target.Height - (size.Height - shadow) + up;
            return new[] {
                new System.Windows.Controls.Primitives.CustomPopupPlacement(new Point(right, down), System.Windows.Controls.Primitives.PopupPrimaryAxis.Horizontal),
                new System.Windows.Controls.Primitives.CustomPopupPlacement(new Point(right, upY), System.Windows.Controls.Primitives.PopupPrimaryAxis.Horizontal),
                new System.Windows.Controls.Primitives.CustomPopupPlacement(new Point(left, down), System.Windows.Controls.Primitives.PopupPrimaryAxis.Horizontal),
                new System.Windows.Controls.Primitives.CustomPopupPlacement(new Point(left, upY), System.Windows.Controls.Primitives.PopupPrimaryAxis.Horizontal) };
        };
        head.Children.Add(pop);
        System.Windows.Automation.AutomationProperties.SetName(counting, Words.Of("ระบบการนับ", "Counting"));
        menu.Items.Add(counting);
        var hold = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(180) };
        Action open = delegate { hold.Stop(); if (pop.IsOpen) return; FillKinds(kinds, g, changed, ""); pop.IsOpen = true; counting.Tag = "open"; };
        shut = delegate { hold.Stop(); pop.IsOpen = false; counting.Tag = null; };        hold.Tick += delegate { open(); };
        // the menu holds the mouse, so MouseEnter does not always come: the highlight of the item does
        var lit = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(MenuItem.IsHighlightedProperty, typeof(MenuItem));
        lit.AddValueChanged(counting, delegate { if (counting.IsHighlighted) hold.Start(); else hold.Stop(); });
        counting.MouseEnter += delegate { hold.Start(); };
        counting.MouseMove += delegate { if (side.Visibility != Visibility.Visible && !hold.IsEnabled) hold.Start(); };
        counting.Click += delegate { open(); };
        counting.PreviewKeyDown += (s, e) => { if (e.Key == Key.Right || e.Key == Key.Enter) { open(); e.Handled = true; } else if (e.Key == Key.Left) { shut(); e.Handled = true; } };
        menu.Closed += delegate { shut(); if (dirty) { dirty = false; win.Dispatcher.BeginInvoke(new Action(AfterKinds)); } };
        }
        if (!g.Auto) { line(); add(Words.Of("ลบเกม", "Delete game"), () => Delete(g)).Foreground = Theme.Brush("#FF6B6B"); }
        else { line(); add(Words.Of("เลิกโหลด", "Remove download"), () => DropPack(g)).Foreground = Theme.Brush("#C93B3B"); } // dark red, unlike the red of Reset all counts; the theme leaves, the counts stay
        // the mouse on another item closes the box, as a submenu does
        var lights = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(MenuItem.IsHighlightedProperty, typeof(MenuItem));
        foreach (var o in menu.Items) { var mi = o as MenuItem; if (mi != null && mi != counting) { mi.MouseEnter += delegate { shut(); }; lights.AddValueChanged(mi, delegate { if (mi.IsHighlighted) shut(); }); } }
        return menu;
    }
    static UIElement Tile(Game g)
    {
        var box = new Border { Width = 32, Height = 32, CornerRadius = new CornerRadius(3), HorizontalAlignment = HorizontalAlignment.Left };
        var icon = g.Auto ? GameArt.Icon(g.Base) : null; // the icon of the game in the Steam library, 32 x 32
        if (icon != null) box.Background = new ImageBrush(icon);
        else
        {
            box.Background = Theme.Brush(g.Color);
            box.Child = new System.Windows.Shapes.Path { Data = (Geometry)Application.Current.Resources["Skull"], Fill = Theme.Brush("#17181D"), Stretch = Stretch.Uniform, Width = 20, Height = 20 };
        }
        return box;
    }
    // The games, like the list of a Steam library: small rows in groups. Only a change of the rows makes them again; MarkList
    // updates the numbers, so a row does not go away under the mouse while a death is counted.
    Dictionary<string, Action> packGet = new Dictionary<string, Action>(); // the download of each game in the list, by its id, for its DLC rows
    void FillList()
    {
        string q = search.Text.Trim();
        Show(F<TextBlock>("SearchHint"), search.Text == ""); Show(F<Button>("SearchClear"), search.Text != "");
        gameList.Children.Clear(); rows.Clear(); packGet.Clear();
        F<Button>("ClearAll").IsEnabled = store.Packs.Count > 0 || store.Games.Any(g => g.Auto && g.Total > 0); // nothing to clear: faint
        FillHome();
        if (!dlcShown) { dlcShown = true; if (store.Current.IsDlc) openDlc.Add(store.Current.Base); }
        int found = 0;
        Func<Game, bool> hit = g => Matches(g.Name, q) || g.Auto && Matches(Store.BuiltIn[g.Id], q);
        foreach (bool group in new[] { true, false })
        {
            // a game shows when it or one of its DLC matches; its DLC rows hang under it
            // every game in the list is supported, so the groups are: on this computer (and the user's own), and not downloaded
            var games = Sorted(store.Games.Where(g => OnComputer(g) == group && !g.IsDlc && (hit(g) || DlcOf(g).Any(hit)))).ToList();
            if (games.Count == 0) continue;
            found += games.Count;
            string name = GroupName(group);
            bool closed = closedGroups.Contains(group) && q == "";
            var label = new StackPanel { Orientation = Orientation.Horizontal };
            label.Children.Add(new System.Windows.Shapes.Path { Style = (Style)win.FindResource("Stroke"), Stroke = Theme.Brush("#B0B3BD"), StrokeThickness = 1.4, Width = 12, Height = 12, Data = Geometry.Parse(closed ? "M4,2 L8,6 L4,10" : "M2,4 L6,8 L10,4"), VerticalAlignment = VerticalAlignment.Center });
            label.Children.Add(new TextBlock { Text = name + " (" + games.Count + ")", FontSize = 13, Foreground = Theme.Brush("#B0B3BD"), Margin = new Thickness(7, 0, 0, 0) });
            var head = new Button { Content = label, Height = 28, Padding = new Thickness(13, 0, 0, 0), HorizontalContentAlignment = HorizontalAlignment.Left, Background = Brushes.Transparent };
            System.Windows.Automation.AutomationProperties.SetName(head, name);
            bool key = group;
            head.Click += delegate { if (!closedGroups.Remove(key)) closedGroups.Add(key); FillList(); };
            gameList.Children.Add(head);
            if (closed) continue;
            foreach (var g in games)
            {
                var parts = DlcOf(g).ToList();
                if (parts.Count == 0) { gameList.Children.Add(Row(g, q, false)); continue; }
                bool open = openDlc.Contains(g.Id) || q != "" && parts.Any(hit);
                var holder = new Grid();
                holder.Children.Add(Row(g, q, true));
                // the arrow that opens the DLC, at the front of the row
                var arrow = new Button { Style = (Style)win.FindResource("Icon"), Width = 22, Height = 24, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0),
                    ToolTip = open ? Words.Of("ซ่อน DLC", "Hide DLC") : string.Format(Words.Of("DLC {0} รายการ", "{0} DLC"), parts.Count),
                    Content = new System.Windows.Shapes.Path { Style = (Style)win.FindResource("Stroke"), Stroke = Theme.Brush("#B0B3BD"), StrokeThickness = 1.5, Width = 12, Height = 12, Data = Geometry.Parse(open ? "M2,4 L6,8 L10,4" : "M4,2 L8,6 L4,10") } };
                System.Windows.Automation.AutomationProperties.SetName(arrow, "DLC " + g.Name);
                string id = g.Id;
                arrow.Click += delegate { if (!openDlc.Remove(id)) openDlc.Add(id); FillList(); };
                holder.Children.Add(arrow);
                gameList.Children.Add(holder);
                if (open) foreach (var d in parts.Where(d => openDlc.Contains(g.Id) || q == "" || hit(d) || hit(g))) gameList.Children.Add(Row(d, q, false));
            }
        }
        Show(F<StackPanel>("NoMatch"), found == 0 && q != "");
        F<TextBlock>("CreateTypedText").Text = Words.Of("สร้าง", "Create") + " \"" + q + "\"";
        MarkList();
    }
    bool OnComputer(Game g) { return !g.Auto || installed.Contains(g.Id); } // a game made by the user is always here
    static string GroupName(bool here) { return here ? Words.Of("อยู่บนเครื่อง", "On this computer") : Words.Of("เกมที่มีให้โหลด", "Available games"); }
    // The DLC of a game, in the order they came out.
    IEnumerable<Game> DlcOf(Game g) { return store.Games.Where(d => d.IsDlc && d.Base == g.Id).OrderBy(d => d.Released, StringComparer.Ordinal); }
    int Whole(Game g) { return g.Total + DlcOf(g).Sum(d => d.Total); } // the game with its DLC
    // The order that the user chose. The games on this computer always come first.
    IEnumerable<Game> Sorted(IEnumerable<Game> games)
    {
        var thai = StringComparer.Create(new CultureInfo("th-TH"), true);
        var here = games.OrderBy(g => g.Auto && !installed.Contains(g.Id) ? 1 : 0);
        switch (store.Sort)
        {
            case "za": return here.ThenByDescending(g => g.Name, thai);
            case "most": return here.ThenByDescending(Whole).ThenBy(g => g.Name, thai);
            case "least": return here.ThenBy(Whole).ThenBy(g => g.Name, thai);
            case "new": return here.ThenBy(g => g.Released == "" ? 1 : 0).ThenByDescending(g => g.Released, StringComparer.Ordinal).ThenBy(g => g.Name, thai); // own games have no date: last
            case "old": return here.ThenBy(g => g.Released == "" ? 1 : 0).ThenBy(g => g.Released, StringComparer.Ordinal).ThenBy(g => g.Name, thai);
            default: return here.ThenBy(g => g.Name, thai);
        }
    }
    static string SortName(string s)
    {
        return s == "za" ? Words.Of("ชื่อ ฮ-ก (Z-A)", "Name, Z to A") : s == "most" ? Words.Of("จำนวน มากไปน้อย", "Count, high to low") : s == "least" ? Words.Of("จำนวน น้อยไปมาก", "Count, low to high")
            : s == "new" ? Words.Of("วันที่ออก ใหม่ไปเก่า", "Release date, newest first") : s == "old" ? Words.Of("วันที่ออก เก่าไปใหม่", "Release date, oldest first") : Words.Of("ชื่อ ก-ฮ (A-Z)", "Name, A to Z");
    }
    // Right click on the sort button: the list of all orders; the one in use stands out
    ContextMenu SortMenu()
    {
        var menu = new ContextMenu { Style = (Style)win.FindResource("Menu") };
        foreach (var k in Store.Sorts)
        {
            string key = k;
            var row = new DockPanel();
            // the order in use: its mark is filled blue and its name is bright and bold; the others are dim (no check mark)
            var label = SortMark(key, 9.5);
            var mark = new Border { Width = 34, Height = 18, CornerRadius = new CornerRadius(3), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center, Child = label };
            row.Children.Add(mark);
            var name = new TextBlock { Text = SortName(key), VerticalAlignment = VerticalAlignment.Center };
            row.Children.Add(name);
            var item = new MenuItem { Header = row, Style = (Style)win.FindResource("MenuRow") };
            Action show = delegate
            {
                bool on = store.Sort == key;
                mark.Background = Theme.Brush(on ? "#8FD3E6" : "#148FD3E6"); mark.BorderBrush = Theme.Brush(on ? "#8FD3E6" : "#338FD3E6");
                label.Foreground = Theme.Brush(on ? "#17181D" : "#8FD3E6");
                name.Foreground = Theme.Brush(on ? "#F3F6F4" : "#9A9EAA"); name.FontWeight = on ? FontWeights.SemiBold : FontWeights.Normal;
                System.Windows.Automation.AutomationProperties.SetName(item, SortName(key) + (on ? Words.Of(" (ใช้อยู่)", " (in use)") : ""));
            };
            show();
            item.Click += delegate { store.Sort = key; Save(); SortTip(); FillList(); };
            menu.Items.Add(item);
            menu.Opened += delegate { show(); };
        }
        return menu;
    }
    void SortTip()
    {
        var b = F<Button>("SortList");
        string t = Words.Of("เรียงตาม: ", "Sort: ") + SortName(store.Sort) + Words.Of(" (เกมที่อยู่บนเครื่องขึ้นก่อนเสมอ)"," (games on this computer first)");
        b.ToolTip = t; System.Windows.Automation.AutomationProperties.SetName(b, t);
        // the sort icon on top, and under it a tiny label of the order in use
        var both = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        both.Children.Add(new System.Windows.Shapes.Path { Style = (Style)win.FindResource("Stroke"), Stroke = Theme.Brush("#B0B3BD"), StrokeThickness = 1.4, Stretch = Stretch.Uniform,
            Width = 13, Height = 10, HorizontalAlignment = HorizontalAlignment.Center, Data = Geometry.Parse("M2,4 H10 M2,8 H8 M2,12 H6 M12.5,3 V13 M10.5,11 L12.5,13 L14.5,11") });
        var label = SortMark(store.Sort, 7.5); label.Margin = new Thickness(0, 1, 0, -2);
        both.Children.Add(label);
        b.Content = both;
    }
    // The label under the sort icon. The orders come in pairs, and each pair is one label turned around:
    // A-Z / Z-A, 4321 / 1234 (count, high to low / low to high), NEW / OLD (release date). The same mark is in the right-click list.
    static TextBlock SortMark(string s, double size)
    {
        string t = s == "za" ? "Z-A" : s == "most" ? "4321" : s == "least" ? "1234" : s == "new" ? "NEW" : s == "old" ? "OLD" : "A-Z";
        return new TextBlock { Text = t, FontSize = size, FontWeight = FontWeights.Bold, Foreground = Theme.Brush("#8FD3E6"), FontFamily = new FontFamily("Segoe UI"),
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, LineHeight = size + 0.5, LineStackingStrategy = LineStackingStrategy.BlockLineHeight };
    }
    // "silk song" finds Silksong too
    static bool Matches(string name, string q) { return name.Replace(" ", "").IndexOf(q.Replace(" ", ""), StringComparison.OrdinalIgnoreCase) >= 0; }
    void MarkList()
    {
        bool isNew = page == pageEdit && editing == null;
        var marked = page == pageEdit ? editing : AtHome ? null : store.Current;
        foreach (var r in rows)
        {
            var g = (Game)r.Key.Tag;
            bool on = g == marked;
            r.Key.Background = on ? Theme.Brush("#3D4658") : Brushes.Transparent;
            if (on) r.Value.ClearValue(TextBlock.ForegroundProperty); else r.Value.Foreground = Theme.Brush("#B0B3BD");
            r.Value.Text = g.Total.ToString(CultureInfo.InvariantCulture);
            System.Windows.Automation.AutomationProperties.SetHelpText(r.Key, string.Format(Words.Of("ตาย {0} ครั้ง", "{0} deaths"), g.Total) + (on ? Words.Of(" เลือกอยู่", ", selected") : ""));
        }
        F<Button>("NewGame").Background = Theme.Brush(isNew ? "#3D4658" : "#17181D");
    }
    // Every row of a game leaves room at its front for the arrow that opens the DLC. A DLC row sits a step to the right, with a smaller icon.
    Button Row(Game g, string q, bool room)
    {
        bool part = g.IsDlc;
        var line = new Grid { Width = part ? 324 : 344 }; // the list is 380 wide, so long names fit
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(part ? 34 : 42) });
        line.ColumnDefinitions.Add(new ColumnDefinition());
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(74) });
        bool here = !g.Auto || installed.Contains(g.Id);
        var tile = (FrameworkElement)Tile(g);
        if (part) { tile.LayoutTransform = new ScaleTransform(0.75, 0.75); tile.VerticalAlignment = VerticalAlignment.Center; }
        if (!here) tile.Opacity = 0.45;
        line.Children.Add(tile);
        var name = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, FontSize = 14.5, FontWeight = FontWeights.Normal };
        int at = g.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase);
        int length = at < 0 ? 0 : q.Length; // a match without its spaces has no mark
        at = Math.Max(0, at);
        name.Inlines.Add(new Run(g.Name.Substring(0, at)));
        name.Inlines.Add(new Run(g.Name.Substring(at, length)) { Foreground = Theme.Brush("#8FD3E6"), FontWeight = FontWeights.SemiBold });
        name.Inlines.Add(new Run(g.Name.Substring(at + length)));
        var total = new TextBlock { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, FontSize = 13.5, FontWeight = FontWeights.SemiBold };
        var text = new StackPanel { Margin = new Thickness(0, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(name);
        if (part) name.FontSize = 13.5;
        TextBlock note = null;
        if (!here && part) name.Foreground = Theme.Brush("#B0B3BD"); // "Not downloaded" is on the row of its game
        else if (!here) { name.Foreground = Theme.Brush("#B0B3BD"); note = new TextBlock { Text = NotHere(), FontSize = 12, FontWeight = FontWeights.Normal, Foreground = Theme.Brush("#8F939F") }; text.Children.Add(note); }
        // a faint box with a skull and the number. Its size is the same for every number.
        var skull = new System.Windows.Shapes.Path { Data = (Geometry)win.FindResource("Skull"), Stretch = Stretch.Uniform, Width = 13, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        skull.SetBinding(System.Windows.Shapes.Shape.FillProperty, new System.Windows.Data.Binding("Foreground") { Source = total });
        var inside = new Grid();
        inside.Children.Add(skull); inside.Children.Add(total);
        var box = new Border { Child = inside, Height = 24, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1), BorderBrush = Theme.Brush("#33FFFFFF"), Background = Theme.Brush("#0DFFFFFF") };
        if (!here) box.Opacity = 0.6;
        bool counted = Counted(g);
        // a game that counts nothing has no box: a + shows under the mouse, and the row opens the kinds of counting
        // the same size as the box of a counted game, but faint and dashed: an empty place for a counter
        var plus = new Grid { Height = 24, IsHitTestVisible = false }; // always there: the game is downloaded, but counts nothing yet
        plus.Children.Add(new System.Windows.Shapes.Rectangle { RadiusX = 5, RadiusY = 5, Stroke = Theme.Brush("#59FFFFFF"), StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 3, 2.5 }, Fill = Theme.Brush("#08FFFFFF"), SnapsToDevicePixels = true });
        plus.Children.Add(new System.Windows.Shapes.Path { Data = Geometry.Parse("M5,0 V10 M0,5 H10"), Stroke = Theme.Brush("#8CFFFFFF"), StrokeThickness = 1.5, Width = 10, Height = 10, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
        // a game that is not downloaded shows the download box instead, and can do nothing else until it is downloaded
        bool ready = Ready(g);
        if (here && !ready) NotReady(tile, name, text, part);
        var mark = !ready ? null : counted ? (FrameworkElement)box : part ? null : plus;
        Grid.SetColumn(text, 1);
        line.Children.Add(text);
        if (mark != null) { Grid.SetColumn(mark, 2); line.Children.Add(mark); }
        var pick = new Button { Content = line, Tag = g, Height = part ? 36 : 44, Padding = new Thickness(part ? 47 : 27, 0, 0, 0), HorizontalContentAlignment = HorizontalAlignment.Left };
        pick.Resources["Radius"] = new CornerRadius(0);
        Faint(pick);
        System.Windows.Automation.AutomationProperties.SetName(pick, g.Name);
        if (part) System.Windows.Automation.AutomationProperties.SetName(pick, "DLC " + g.Name);
        if (!ready && part)
        {
            // a DLC comes in the pack of its game: a click on it downloads the game, and so all its DLC at once
            System.Windows.Automation.AutomationProperties.SetHelpText(pick, Words.Of("โหลดพร้อมเกมหลัก", "Downloads with its game"));
            string baseId = g.Base;
            pick.Click += delegate { Action get; if (packGet.TryGetValue(baseId, out get)) get(); };
            rows[pick] = total;
            return pick;
        }
        if (!ready)
        {
            // a click, or Download in its menu: the slot fills while the pack comes, then the row is a normal row
            UIElement packIcon;
            Grid pack;
            if (here) { pack = PackBox(pick, out packIcon); Grid.SetColumn(pack, 2); line.Children.Add(pack); } // installed: the download button, like a number box
            else { pack = HoverPack(pick, tile, note, out packIcon); line.Children.Add(pack); } // not installed: a faint download arrow over the logo, under the mouse
            Action download = delegate { if (pick.IsEnabled) RowLoad(pick, line, pack, g.Base, delegate { GetPack(g); FillList(); Refresh(); Opened(g); }, PackTime); }; // the whole row fills like a bar
            KeepLoading(pick, line, pack, g.Base);
            packGet[g.Base] = download; // its DLC rows download through it
            var only = new ContextMenu { Style = (Style)win.FindResource("Menu") };
            var get = new MenuItem { Header = Words.Of("ดาวน์โหลด", "Download"), Style = (Style)win.FindResource("MenuRow"), Foreground = Theme.Brush("#8FD3E6") };
            get.Click += delegate { win.Dispatcher.BeginInvoke(download); };
            only.Items.Add(get);
            pick.ContextMenu = only;
            System.Windows.Automation.AutomationProperties.SetHelpText(pick, Words.Of("ยังไม่ได้โหลด กดเพื่อโหลด", "Not downloaded, press to download"));
            pick.Click += delegate { download(); };
            rows[pick] = total;
            return pick;
        }
        // The number box: a left click switches the kind of counting it shows, a right click manages it (resets, remove).
        // The + of a game that counts nothing is the only way to add a counting. Anywhere else on the row: the menu of the game.
        var menu = MenuOf(g);
        pick.ContextMenu = menu;
        Func<bool> onMark = () =>
        {
            if (mark == null || mark.ActualWidth == 0 || !(InputManager.Current.MostRecentInputDevice is MouseDevice)) return false;
            var spot = Mouse.GetPosition(mark);
            return spot.X >= -2 && spot.Y >= -4 && spot.X <= mark.ActualWidth + 2 && spot.Y <= mark.ActualHeight + 4;
        };
        Action<ContextMenu> under = m => { m.PlacementTarget = mark; m.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom; m.IsOpen = true; };
        if (counted)
        {
            var manage = ManageMenu(g);
            pick.ContextMenuOpening += (s, e) => { if (e.CursorLeft >= 0 && onMark()) { e.Handled = true; under(manage); } };
            pick.Click += delegate { if (onMark()) under(SwitchMenu(g)); else Pick(g); };
        }
        else
        {
            var kinds = KindMenu(g);
            System.Windows.Automation.AutomationProperties.SetHelpText(pick, Words.Of("ยังไม่ได้นับ กด + เพื่อเพิ่มการนับ", "Not counted yet, press + to add a counting"));
            pick.Click += delegate
            {
                if (onMark()) { under(kinds); return; }
                menu.PlacementTarget = pick; menu.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint; menu.IsOpen = true; // the same as the right button
            };
        }
        rows[pick] = total;
        return pick;
    }

    // ---- counting ----
    void CommitCount()
    {
        int v;
        if (int.TryParse(count.Text, out v) && v >= 0 && v <= Store.Max && v != store.Current.Total) { store.Current.Total = v; Save(); }
        Refresh();
    }
    void Change(Game g, int d)
    {
        if (!g.Add(d)) return;
        Save(); Refresh();
        if (d < 0 || g != Chosen) return;
        banner.Bump();
    }
    void KeyChange(int d)
    {
        if (Chosen != null) Change(Chosen, d);
        else Say(Words.Of("เลือกเกมก่อน แล้วค่อยกดนับ", "Choose a game first, then count"));
    }
    AutoState AutoOf(Game g) { AutoState s; return auto.TryGetValue(g.Base, out s) ? s : AutoState.NoGame; }
    bool Counts(string id) { return store.AutoOn && allowed.Contains(id) && Ready(store.Find(id)); }
    void AutoChanged(string id, AutoState s)
    {
        bool opened = AutoOf(store.Find(id)) == AutoState.NoGame;
        auto[id] = s;
        if (s == AutoState.NoGame) { allowed.Remove(id); if (noteGame == id) CloseNote(); }
        else if (opened && store.AutoOn && Ready(store.Find(id))) { if (store.AutoAsk && s != AutoState.Failed) OpenNote(id); else Allow(id); }
        Refresh();
    }
    // Counts this game until it closes, and shows its count.
    void Allow(string id)
    {
        if (!store.AutoOn || AutoOf(store.Find(id)) == AutoState.NoGame || !Ready(store.Find(id))) return;
        allowed.Add(id);
        if (noteGame == id) CloseNote();
        if (store.Current.Base != id) { CommitCount(); store.CurrentId = id; Save(); } // a chosen DLC of this game stays
        AddDeath(store.Find(id), false); // a game that counts by itself counts deaths
        if (AtHome && page != pageEdit && page != pageSet) Go(pageMain); else Refresh();
    }
    void SetAuto(bool on)
    {
        store.AutoOn = on;
        if (on) foreach (var a in auto) { if (a.Value != AutoState.NoGame && Ready(store.Find(a.Key))) allowed.Add(a.Key); } // the user just asked for it
        else { allowed.Clear(); CloseNote(); }
        Save(); Refresh();
    }

    // ---- the question when a game opens ----
    T Note<T>(string n) where T : class { return (T)((FrameworkElement)note.Content).FindName(n); }
    void MakeNote()
    {
        FrameworkElement box;
        using (var s = Res("Notice.xaml")) box = (FrameworkElement)XamlReader.Load(s);
        note = new Window { Title = "Death Count Notice", WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = null, Topmost = true, ShowInTaskbar = false,
            ShowActivated = false, ResizeMode = ResizeMode.NoResize, SizeToContent = SizeToContent.WidthAndHeight, Content = box };
        note.Closing += (o, e) => { e.Cancel = true; CloseNote(); }; // it opens again for the next game
        note.Resources.Add(typeof(Button), win.FindResource(typeof(Button)));
        noteHwnd = new WindowInteropHelper(note).EnsureHandle();
        SetWindowLong(noteHwnd, -20, GetWindowLong(noteHwnd, -20) | 0x80 | 0x08000000); // tool window, no activate: the game keeps the keyboard
        Note<Button>("Yes").Click += delegate
        {
            string id = noteGame;
            noteGame = null; // keeps the box open for the answer
            Allow(id);
            if (!Counts(id)) { CloseNote(); return; }
            noteGame = id; noteLeft = 3;
            Note<TextBlock>("Line").Text = Words.Of("เริ่มนับให้แล้ว", "Counting now");
            Note<Grid>("Buttons").Visibility = Visibility.Hidden;
            noteTick.Stop(); noteTick.Start();
        };
        Note<Button>("No").Click += delegate { CloseNote(); };
        noteTick = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        noteTick.Tick += delegate { if (--noteLeft <= 0) CloseNote(); else NoteCount(); };
    }
    void NoteCount() { Note<Button>("No").Content = Words.Of("ไม่ใช้รอบนี้", "Not this time") + " (" + noteLeft + ")"; }
    void OpenNote(string id)
    {
        var g = store.Find(id);
        Theme.Apply(note.Resources, g.Look, Theme.Colors[0]);
        noteGame = id; noteLeft = 15;
        foreach (string b in new[] { "Yes", "No" })
            if (id == Store.UndertaleId) Note<Button>(b).Style = (Style)win.FindResource("Soul"); else Note<Button>(b).ClearValue(FrameworkElement.StyleProperty);
        Show(Note<Image>("MaskArt"), id == Store.SilksongId); Show(Note<UIElement>("HeartArt"), id == Store.UndertaleId);
        Note<TextBlock>("Title").Text = string.Format(Words.Of("เปิด {0} แล้ว", "{0} is open"), g.Name);
        Note<TextBlock>("Line").Text = Words.Of("นับจำนวนตายให้ไหม", "Count your deaths?");
        Note<Grid>("Buttons").Visibility = Visibility.Visible;
        NoteCount();
        var area = SystemParameters.WorkArea;
        note.Show();
        note.Left = area.Right - note.ActualWidth - 20; note.Top = area.Bottom - note.ActualHeight - 20;
        noteTick.Stop(); noteTick.Start();
    }
    void CloseNote() { noteTick.Stop(); noteGame = null; note.Hide(); }

    void ApplyTheme()
    {
        var g = store.Current;
        bool own = page == pageMain || page == pageSet && !AtHome, silk = own && g.Base == Store.SilksongId, under = own && g.Base == Store.UndertaleId, er = own && g.Base == Store.EldenId;
        Theme.Apply(card.Resources, own ? g.Look : "plain", page == pageEdit ? EditColor : g.Auto ? Theme.Colors[0] : g.Color);
        Show(F<Canvas>("Silk"), silk);
        F<Canvas>("Silk").Opacity = page == pageMain ? 1 : 0.4;
        foreach (string n in new[] { "Cloak", "MaskArt", "Filigree" }) Show(win.FindName(n), silk);
        foreach (string n in new[] { "Grace", "RingArt", "GraceLine" }) Show(win.FindName(n), er); // the ring and the grace light of Elden Ring
        Show(win.FindName("StarArt"), false); // the star sits in the middle of the line now
        Show(win.FindName("CrackArt"), false); Show(win.FindName("Dashes"), under); // the heart of Undertale sits in the middle of the dashes
        F<StackPanel>("Middle").Margin = new Thickness(0, silk ? 56 : under ? 83 : er ? 128 : 60, 0, 0);
        Show(win.FindName("AutoRow"), g.Self && page == pageMain); Show(win.FindName("SkullArt"), g.Look == "plain");
        F<Grid>("ArtBox").Height = under || er ? 0 : 66;
        count.ClearValue(Control.ForegroundProperty);
        count.Height = silk || er ? 104 : under ? 118 : 150;
        count.FontSize = under ? 80 : er ? (g.Total > 9999 ? 74 : 92) : 94; // a dot of the Undertale digits is 8 px
        today.SetResourceReference(TextBlock.ForegroundProperty, under ? "Text" : "Dim");
        today.FontSize = under ? 18 : er ? 16 : 15; today.Margin = new Thickness(0, under ? 14 : 0, 0, 0);
        foreach (string n in new[] { "Plus", "Minus" }) F<Button>(n).Style = (Style)win.FindResource(under ? "Soul" : "Big");
        // built-in games count by themselves, so both buttons are only for corrections
        F<Button>("Plus").Content = g.Self ? "+1" : Words.Of("ตาย +1", "Death +1");
        F<ColumnDefinition>("MinusCol").Width = g.Self ? new GridLength(1, GridUnitType.Star) : new GridLength(92);
        F<Button>("Plus").ToolTip = g.Self ? Words.Of("แก้ยอดเอง", "Correct the number") : null;
        // the title bar
        Show(F<Button>("Back"), page != pageStart); Show(F<Button>("OpenSet"), page != pageSet && page != pageEdit); Show(F<Button>("EditGame"), page == pageMain && !g.Auto);
        var t = F<TextBlock>("PageTitle");
        bool logo = (under || silk || er) && Store.HasLogo(g);
        F<TextBlock>("CardName").Text = logo ? "" : g.Name; F<Image>("CardLogo").Source = GameArt.Logo(er ? Store.EldenId : Store.UndertaleId); F<Image>("CardLogo").Height = er ? 21 : 18;
        // Elden Ring has a frame: the name sits in its bottom left corner, inside the frame
        F<Image>("CardLogo").Margin = F<TextBlock>("CardName").Margin = er ? new Thickness(28, 0, 14, 14) : new Thickness(14, 0, 14, 0);
        F<Image>("CardLogo").VerticalAlignment = F<TextBlock>("CardName").VerticalAlignment = er ? VerticalAlignment.Bottom : VerticalAlignment.Center;
        F<Image>("CardBigLogo").Source = GameArt.Logo(Store.SilksongId); Show(win.FindName("CardLogo"), logo && (under || er)); Show(win.FindName("CardBigLogo"), logo && silk);
        F<Grid>("Buttons").Margin = new Thickness(14, 0, 14, logo && silk ? 68 : er ? 48 : 40); // the big logo of Silksong sits under the buttons
        t.Text = page == pageStart ? "Game Counting" : page == pageMain || page == pageHome ? "Death Count" : page == pageAdd ? Words.Of("เพิ่มเกม", "Add game") : page == pageSet ? Words.Of("ตั้งค่า", "Settings") : editing == null ? Words.Of("สร้างเกมใหม่", "New game") : Words.Of("แก้ไขเกม", "Edit game");
        t.SetResourceReference(TextBlock.FontFamilyProperty, page == pageMain ? "TitleFont" : "UiFont");
        t.Margin = new Thickness(page == pageStart ? 11 : 4, 0, 6, 0);
        t.SetResourceReference(TextBlock.FontSizeProperty, page == pageMain ? "TitleSize" : "PlainSize");
        SceneCard(g, own ? Look.Of(g.Look) : null);
    }

    // The card of the 8 newer games: the drawing of Art behind it and the places from Scene.cs (y is the baseline, like the mockup)
    NumArt cardNum; Canvas cardHeads; string btnLook;
    void SceneCard(Game g, Look l)
    {
        bool on = l != null && page == pageMain;
        const double H = 460; // the card
        Look.Put(F<ContentControl>("SceneCard"), "card", l, on);
        if (cardHeads == null)
        {
            var grid = (Grid)pageMain; cardHeads = new Canvas { IsHitTestVisible = false };
            grid.Children.Insert(grid.Children.IndexOf(F<StackPanel>("Middle")), cardHeads); // over the picture, behind the number
        }
        Heads.Put(cardHeads, on ? Heads.Card(g, Banner.TotalText(g).Length) : new List<Head>());
        var bar = F<FrameworkElement>("TitleBar");
        if (on && l.head != null) bar.Resources["Text"] = Theme.Brush(l.head); else bar.Resources.Remove("Text");
        // the title takes its colour from the window, not from the bar, so it gets the light colour itself
        var title = F<TextBlock>("PageTitle");
        if (on && l.head != null) title.Foreground = Theme.Brush(l.head); else title.ClearValue(TextBlock.ForegroundProperty);
        bool logo = on && Store.HasLogo(g), mark = on && !logo && l.textMark && string.IsNullOrWhiteSpace(g.Nick);
        Look.Put(F<ContentControl>("SceneName"), "name", l, logo || mark);
        var big = F<Image>("CardBigLogo");
        if (!on)
        {
            count.ClearValue(FrameworkElement.MarginProperty); count.Effect = null; count.RenderTransform = null; count.ClearValue(TextBox.CaretBrushProperty);
            if (cardNum != null) cardNum.Visibility = Visibility.Collapsed;
            F<Button>("Plus").Margin = new Thickness(0); F<Button>("Minus").Margin = new Thickness(8, 0, 0, 0); today.Effect = null;
            today.Height = 24; today.ClearValue(TextBlock.FontWeightProperty);
            big.ClearValue(FrameworkElement.WidthProperty); big.Height = 50; big.Margin = new Thickness(14, 0, 0, 8); big.Stretch = Stretch.Uniform;
            big.HorizontalAlignment = HorizontalAlignment.Left; big.VerticalAlignment = VerticalAlignment.Bottom;
            F<Grid>("Buttons").Height = 50;
            return;
        }
        // the number: its baseline at ny, its middle at nx
        count.FontSize = l.ns * (Banner.TotalText(g).Length > l.shrinkAt ? l.shrink : 1);
        double bl, lh; Look.Line(count.FontFamily, count.FontWeight, count.FontSize, out bl, out lh);
        double top = l.ny - bl, dx = 2 * (l.nx - 170);
        F<Grid>("ArtBox").Height = 0;
        F<StackPanel>("Middle").Margin = new Thickness(0, top, 0, 0);
        count.Height = lh; count.Margin = new Thickness(Math.Max(0, dx), 0, Math.Max(0, -dx), 0);
        count.Foreground = Theme.Brush(l.ink);
        count.Effect = l.glow == null ? null : new DropShadowEffect { Color = Look.C(l.glow), ShadowDepth = 0, BlurRadius = 22, Opacity = 0.9 };
        count.RenderTransformOrigin = new Point(0.5, 0.5); count.RenderTransform = l.skew != 0 ? new SkewTransform(l.skew, 0) : null;
        // a drawn number lies over the box, which keeps the typing and the cursor
        if (cardNum == null)
        {
            var main = (Grid)pageMain; cardNum = new NumArt { Width = 340, Height = H };
            main.Children.Insert(main.Children.IndexOf(F<StackPanel>("Middle")) + 1, cardNum);
            count.TextChanged += delegate { cardNum.Text = count.Text; };
        }
        cardNum.Visibility = l.numArt ? Visibility.Visible : Visibility.Collapsed;
        if (l.numArt)
        {
            count.Foreground = Brushes.Transparent; count.CaretBrush = Theme.Brush(l.ink); cardNum.Effect = count.Effect; count.Effect = null;
            cardNum.Put(l, count.IsKeyboardFocused ? count.Text : Banner.TotalText(g), l.nx, l.ny, l.ns, false, Theme.Brush(l.ink), count.FontFamily);
        }
        else count.ClearValue(TextBox.CaretBrushProperty);
        // today: its baseline at ty
        today.FontSize = l.tsize; today.FontWeight = l.TodayWeight; today.Effect = Look.Hard(l.todayShadow, 1.5); today.Foreground = Theme.Brush(l.today);
        double tb, th; Look.Line(today.FontFamily, today.FontWeight, l.tsize, out tb, out th);
        double tdx = 2 * (l.tx - 170);
        today.Height = th; today.Margin = new Thickness(Math.Max(0, tdx), l.ty - tb - (top + lh), Math.Max(0, -tdx), 0);
        // the buttons
        foreach (string n in new[] { "Plus", "Minus" }) F<Button>(n).Style = (Style)win.FindResource(l.btnW > 0 ? "Drawn" : "Scene");
        double half = (340 - 2 * l.btnSide) / 2, mx = l.btnX2 - l.btnSide - half; // each button has one half of the row
        F<Button>("Plus").Margin = new Thickness(0, 0, l.btnW > 0 ? half - l.btnW : 0, 0);
        F<Button>("Minus").Margin = l.btnW > 0 ? new Thickness(mx, 0, half - mx - l.btnW, 0) : new Thickness(8, 0, 0, 0);
        if (l.btnW > 0 && btnLook != l.id)
        {
            btnLook = l.id;
            F<Button>("Plus").Tag = Look.Part("plus", l).LoadContent(); F<Button>("Minus").Tag = Look.Part("minus", l).LoadContent();
        }
        // the mockup has two buttons of the same width, +1 and -1, for every game
        F<Button>("Plus").Content = "+1"; F<ColumnDefinition>("MinusCol").Width = new GridLength(1, GridUnitType.Star);
        var bt = F<Grid>("Buttons"); bt.Height = l.btnH; bt.Margin = new Thickness(l.btnSide, 0, l.btnSide, H - l.btnTop - l.btnH);
        // the name: the logo from Steam, the name drawn as text, or the name the user typed
        F<TextBlock>("CardName").Text = logo || mark ? "" : g.Name; Show(win.FindName("CardLogo"), false);
        F<TextBlock>("CardName").Margin = new Thickness(14, 0, 14, 0); F<TextBlock>("CardName").VerticalAlignment = VerticalAlignment.Center;
        Show(big, logo);
        if (logo) Look.Fit(big, GameArt.Logo(g.Base), l.lx, l.lb, l.lw, l.lh, l.lmid, H);
        foreach (string n in new[] { "Cloak", "MaskArt", "Filigree", "Grace", "RingArt", "GraceLine", "Dashes", "SkullArt" }) Show(win.FindName(n), false);
    }

    bool Waits(Game g) { return store.AutoOn && AutoOf(g) != AutoState.NoGame && !Counts(g.Base); } // the game is open, but the user did not say yes
    Status StatusOf(Game g) { return Status.Of(store.AutoOn, Waits(g), Counts(g.Base) ? AutoOf(g) : AutoState.NoGame); }
    void Refresh()
    {
        var g = store.Current;
        ApplyTheme();
        var shown = Chosen ?? Banner.Empty();
        var now = shown.Self ? StatusOf(shown) : null;
        banner.Update(store, shown, now); preview.Update(store, shown, now);
        if (overHwnd != IntPtr.Zero && BannerWanted != over.IsVisible) ApplyOverlay();
        if (page == pageHome) foreach (var h in homes) h.Value.Update(store, store.Find(h.Key), null, true, true, true, true);
        count.Text = g.Total.ToString(CultureInfo.InvariantCulture);
        today.Text = Words.Of("วันนี้ ", "Today ") + g.TodayCount() + Words.Of(" ครั้ง", "");
        shownDay = Game.DayKey;
        // the status in the title bar of the card; its tooltip has the long text
        var row = F<Button>("AutoRow");
        bool waits = Waits(g);
        StatusOf(g).Draw(F<System.Windows.Shapes.Path>("AutoIcon"), autoText);
        if (waits) autoText.Text = Words.Of("กดเริ่มนับ", "Start count");
        row.Focusable = waits; row.Cursor = waits ? Cursors.Hand : Cursors.Arrow;
        row.BorderBrush = waits ? Theme.Brush("#F0B429") : Brushes.Transparent;
        var state = Counts(g.Base) ? AutoOf(g) : AutoState.NoGame;
        string full = !store.AutoOn ? Words.Of("ปิดนับอัตโนมัติอยู่ เปิดได้ในตั้งค่า", "Automatic count is off. Turn it on in Settings.") : waits ? Words.Of("เกมเปิดอยู่ กดเพื่อนับอัตโนมัติ", "The game is open. Click to count automatically.")
            : state == AutoState.Counting ? Words.Of("กำลังนับให้อัตโนมัติ", "Counting automatically") : state == AutoState.Linking ? Words.Of("เจอเกมแล้ว เข้าเซฟเพื่อเริ่มนับ", "Game found, open a save to start")
            : state == AutoState.Failed ? Words.Of("อ่านเกมไม่ได้ กด +1 แทนก่อน", "Cannot read the game, use +1")
            : store.AutoAsk ? Words.Of("เปิดเกมแล้วจะถามก่อนนับ", "Will ask when the game opens") : Words.Of("เปิดเกมแล้วจะนับให้เอง", "Will count when the game opens");
        row.ToolTip = full;
        System.Windows.Automation.AutomationProperties.SetName(row, full);
        MarkList();
        server.State = new JavaScriptSerializer().Serialize(new
        {
            id = shown.Id, game = shown.Name, logo = Store.LogoOf(shown), deaths = shown.Total, today = shown.TodayCount(), totalText = Banner.TotalText(shown), todayNumber = Banner.TodayNumber(shown), theme = shown.Look, color = shown.Color,
            auto = !store.AutoOn ? "Off" : Waits(shown) ? "Waiting" : (Counts(shown.Base) ? AutoOf(shown) : AutoState.NoGame).ToString(), status = now,
            style = store.Style, todayWord = Banner.TodayWord(), todayText = Banner.TodayText(shown), lang = Words.En ? "en" : "th",
            show = new { name = store.ShowName, total = store.ShowTotal, today = store.ShowToday, art = store.ShowArt }, opacity = store.BannerOpacity,
            scene = Look.Of(shown.Look), heads = Heads.Banner(Look.Of(shown.Look), shown, store.Style, store.ShowName, store.ShowTotal, store.ShowToday, store.ShowArt), headsLogo = Heads.Logo, mark = string.IsNullOrWhiteSpace(shown.Nick) // the places of the 8 newer games; mark: their name may be drawn as text
        });
    }

    // ---- overlay ----
    bool BannerWanted { get { return store.OverlayOn && Chosen != null; } } // no banner on the game while no game is chosen; the OBS page stays
    void ToggleOverlay() { store.OverlayOn = !store.OverlayOn; ApplyOverlay(); Save(); }
    void ApplyScale()
    {
        banner.Root.LayoutTransform = new ScaleTransform(store.Scale, store.Scale);
        int percent = (int)Math.Round(store.Scale * 100);
        scaleText.Text = percent.ToString(CultureInfo.InvariantCulture);
        for (int i = 0; i < 7; i++) tickText[i].FontWeight = percent == 50 + i * 25 ? FontWeights.Bold : FontWeights.Normal;
        PlaceOverlay();
    }
    // A number that is too big turns red while it is typed. One that is too small can still grow, so it waits for CommitScale.
    void CheckScale()
    {
        int v;
        bool big = int.TryParse(scaleText.Text, out v) && v > 200;
        if (big) scaleText.Foreground = scaleNote.Foreground; else scaleText.ClearValue(Control.ForegroundProperty);
        Show(scaleNote, big || scaleEnd.IsEnabled);
    }
    // A typed size can be any number, for example 110. The slider stops only at its marks.
    void CommitScale()
    {
        int v;
        if (int.TryParse(scaleText.Text, out v))
        {
            int ok = Math.Max(50, Math.Min(200, v));
            if (ok != v) { scaleEnd.Stop(); scaleEnd.Start(); }
            scale.Value = ok;
        }
        ApplyScale();
    }
    void MakeTicks()
    {
        const double first = 5, step = 284 / 6.0; // the slider is 294 wide and its thumb 10
        for (int i = 0; i < 7; i++)
        {
            var line = new Border { Width = 1.5, Height = 16 };
            line.SetResourceReference(Border.BackgroundProperty, "Rim");
            Canvas.SetLeft(line, first + i * step - 0.75); Canvas.SetTop(line, 3);
            tickText[i] = new TextBlock { Text = (50 + i * 25).ToString(CultureInfo.InvariantCulture), Width = 40, TextAlignment = TextAlignment.Center, FontSize = 11.5 };
            Canvas.SetLeft(tickText[i], first + i * step - 20); Canvas.SetTop(tickText[i], 22);
            F<Canvas>("Ticks").Children.Add(line); F<Canvas>("Ticks").Children.Add(tickText[i]);
        }
    }
    // Dragging by the move icon. It uses the messages of Windows, because WPF drops the first click on a window that just began to take the mouse.
    IntPtr MoveHook(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
    {
        if (msg == 0x0201 && clickable) // button down
        {
            int at = GetMessagePos(); // where the button went down; the mouse can be further already
            var corner = over.PointToScreen(new Point(0, 0));
            grabX = corner.X - (short)at; grabY = corner.Y - (short)(at >> 16);
            SetCapture(h);
            moving = handled = true;
        }
        else if (msg == 0x0200 && moving) { DragOverlay(); handled = true; }
        else if (msg == 0x0202 && moving) { DragOverlay(); ReleaseCapture(); handled = true; }
        else if (msg == 0x0215 && moving) // the drag ended, also when another window took the mouse
        {
            moving = false;
            store.X = over.Left; store.Y = over.Top; PlaceOverlay(); store.X = over.Left; store.Y = over.Top;
            Save();
        }
        return IntPtr.Zero;
    }
    void DragOverlay()
    {
        var now = Pointer();
        var p = HwndSource.FromHwnd(overHwnd).CompositionTarget.TransformFromDevice.Transform(new Point(now.X + grabX, now.Y + grabY));
        over.Left = p.X; over.Top = p.Y;
    }
    // Keeps the whole banner, and so its move icon, on the screen that has most of it.
    void PlaceOverlay()
    {
        double w = Banner.Width * store.Scale, h = Banner.Height * store.Scale;
        var dpi = HwndSource.FromHwnd(overHwnd).CompositionTarget.TransformToDevice;
        var at = new System.Drawing.Rectangle((int)(store.X * dpi.M11), (int)(store.Y * dpi.M22), (int)(w * dpi.M11), (int)(h * dpi.M22));
        var b = System.Windows.Forms.Screen.FromRectangle(at).Bounds;
        over.Left = Math.Max(b.Left / dpi.M11, Math.Min(store.X, b.Right / dpi.M11 - w));
        over.Top = Math.Max(b.Top / dpi.M22, Math.Min(store.Y, b.Bottom / dpi.M22 - h));
    }
    void ApplyOverlay()
    {
        if (BannerWanted) { over.Show(); pointer.Start(); } else { over.Hide(); pointer.Stop(); }
        SetClickable(false);
        overlayToggle.IsChecked = store.OverlayOn;
    }
    static CursorInfo Pointer()
    {
        var c = new CursorInfo { Size = Marshal.SizeOf(typeof(CursorInfo)) };
        GetCursorInfo(ref c);
        return c;
    }
    // Clicks go through the banner to the game. Only the move icon takes the mouse, and only while the game shows a pointer.
    void WatchPointer()
    {
        if (moving) return;
        var c = Pointer();
        var p = banner.Move.PointFromScreen(new Point(c.X, c.Y));
        bool on = (c.Flags & 1) != 0 && p.X >= 0 && p.Y >= 0 && p.X < banner.Move.ActualWidth && p.Y < banner.Move.ActualHeight;
        if (on != clickable) SetClickable(on);
    }
    void SetClickable(bool on)
    {
        clickable = on;
        int ex = GetWindowLong(overHwnd, -20) | 0x80 | 0x08000000; // tool window, no activate
        SetWindowLong(overHwnd, -20, on ? ex & ~0x20 : ex | 0x20);
        banner.Move.Background = on ? Theme.Brush("#40FFFFFF") : Brushes.Transparent;
    }

    // ---- hotkeys ----
    void RegisterKeys()
    {
        for (int i = 0; i < 3; i++)
        {
            UnregisterHotKey(hwnd, i + 1);
            keyOk[i] = RegisterHotKey(hwnd, i + 1, store.Keys[i].Mod | 0x4000, store.Keys[i].Vk); // 0x4000: holding the key counts once
            if (keyOk[i] && Plain(i) && !gameFront) UnregisterHotKey(hwnd, i + 1); // free again: it was only a check that no other program has it
            keyButtons[i].Content = store.Keys[i].ToString();
            if (keyOk[i]) keyButtons[i].ClearValue(Control.ForegroundProperty); else keyButtons[i].Foreground = Theme.Brush("#FF9C85");
        }
        int bad = Array.IndexOf(keyOk, false);
        if (bad >= 0) Say(string.Format(Words.Of("ปุ่ม {0} ถูกโปรแกรมอื่นใช้อยู่ เปลี่ยนปุ่มได้ในตั้งค่า", "Another program uses {0}. You can change it in Settings."), store.Keys[bad]));
    }
    // A key without Ctrl or Alt (Numpad +, F9) types in other programs, so it counts only while a game is in front.
    // A key with Ctrl or Alt counts everywhere.
    bool Plain(int i) { return (store.Keys[i].Mod & 3) == 0; }
    void SetGameKeys(bool on)
    {
        if (on == gameFront) return;
        gameFront = on;
        if (capturing >= 0) return; // a new key is being chosen; EndCapture registers them again
        for (int i = 0; i < 3; i++)
            if (keyOk[i] && Plain(i))
            {
                if (on) RegisterHotKey(hwnd, i + 1, store.Keys[i].Mod | 0x4000, store.Keys[i].Vk);
                else UnregisterHotKey(hwnd, i + 1);
            }
    }
    void Front(IntPtr hook, uint ev, IntPtr w, int obj, int child, uint thread, uint time)
    {
        if (w == IntPtr.Zero) return;
        string exe = ExeOf(w);
        if (exe != null) Watcher.Front(Path.GetFileNameWithoutExtension(exe)); // a game came to the front: its watcher starts
        SetGameKeys(IsGame(w, exe));
    }
    bool IsGame(IntPtr w) { return w != IntPtr.Zero && IsGame(w, ExeOf(w)); }
    // A game: a program of a Steam library, a program of a supported game, or any window that fills its whole screen
    bool IsGame(IntPtr w, string exe)
    {
        int pid;
        GetWindowThreadProcessId(w, out pid);
        if (pid == System.Diagnostics.Process.GetCurrentProcess().Id) return false; // this program: its own buttons count
        if (exe != null)
        {
            if (exe.IndexOf(@"\steamapps\common\", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            string file = Path.GetFileName(exe);
            foreach (var g in GameInfo.All) if (g.Exe != null && string.Equals(Path.GetFileName(g.Exe), file, StringComparison.OrdinalIgnoreCase)) return true;
            // Minecraft has no program file of its own name in every version; its window has
            if (new[] { "javaw.exe", "java.exe", "Minecraft.Windows.exe", "ApplicationFrameHost.exe" }.Contains(file, StringComparer.OrdinalIgnoreCase))
            {
                var title = new StringBuilder(64); GetWindowText(w, title, 64);
                if (title.ToString().StartsWith("Minecraft", StringComparison.OrdinalIgnoreCase) && title.ToString().IndexOf("Launcher", StringComparison.OrdinalIgnoreCase) < 0) return true;
            }
            foreach (var s in store.Seen.Values) if (string.Equals(s, exe, StringComparison.OrdinalIgnoreCase)) return true;
        }
        var c = new StringBuilder(64);
        GetClassName(w, c, 64);
        string cls = c.ToString();
        if (cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd") return false; // the desktop and the taskbar
        Rect32 r;
        if (!GetWindowRect(w, out r)) return false;
        var b = System.Windows.Forms.Screen.FromHandle(w).Bounds;
        return r.L <= b.Left && r.T <= b.Top && r.R >= b.Right && r.B >= b.Bottom;
    }
    static string ExeOf(IntPtr w)
    {
        int pid;
        GetWindowThreadProcessId(w, out pid);
        IntPtr h = OpenProcess(0x1000, false, pid); // only asks for the name of the program file
        if (h == IntPtr.Zero) return null;
        try { var s = new StringBuilder(1024); int n = s.Capacity; return QueryFullProcessImageName(h, 0, s, ref n) ? s.ToString() : null; }
        finally { CloseHandle(h); }
    }
    void StartCapture(int i)
    {
        if (capturing >= 0) EndCapture(null);
        for (int k = 0; k < 3; k++) UnregisterHotKey(hwnd, k + 1);
        capturing = i;
        keyButtons[i].Focus();
        keyButtons[i].Content = Words.Of("กดปุ่มใหม่", "Press a key");
        Say(Words.Of("กดปุ่มที่ต้องการ หรือกด Esc เพื่อยกเลิก", "Press the key you want, or Esc to cancel"));
    }
    void EndCapture(HotKey k)
    {
        int i = capturing;
        capturing = -1;
        var old = store.Keys[i];
        Say("");
        if (k != null) store.Keys[i] = k;
        RegisterKeys();
        if (k == null) return;
        if (keyOk[i]) { Save(); Refresh(); Say(string.Format(Words.Of("เปลี่ยนเป็น {0} แล้ว", "Changed to {0}"), k)); return; }
        store.Keys[i] = old;
        RegisterKeys();
        Say(string.Format(Words.Of("ปุ่ม {0} ถูกโปรแกรมอื่นใช้อยู่ เลยใช้ปุ่มเดิมต่อ", "Another program uses {0}, so the old key stays"), k));
    }
    void CaptureKey(object s, KeyEventArgs e)
    {
        if (capturing < 0) return;
        e.Handled = true;
        Key key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key == Key.Escape) { EndCapture(null); return; }
        if (key >= Key.LeftShift && key <= Key.RightAlt || key == Key.LWin || key == Key.RWin) return;
        int mod = (int)Keyboard.Modifiers & 7;
        bool special = key >= Key.F1 && key <= Key.F24 || key >= Key.NumPad0 && key <= Key.Divide
            || key == Key.Pause || key == Key.Scroll || key == Key.Insert || key == Key.Home || key == Key.End || key == Key.PageUp || key == Key.PageDown;
        if (!special && (mod & 3) == 0) { Say(Words.Of("ปุ่มนี้ใช้พิมพ์หรือเล่นเกม ให้กดคู่กับ Ctrl หรือ Alt หรือใช้ปุ่ม F1 ถึง F11", "This key is for typing or playing. Press it with Ctrl or Alt, or use F1 to F11.")); return; }
        var k = new HotKey { Mod = mod, Vk = KeyInterop.VirtualKeyFromKey(key) };
        for (int i = 0; i < 3; i++)
            if (i != capturing && store.Keys[i].Mod == k.Mod && store.Keys[i].Vk == k.Vk) { Say(string.Format(Words.Of("ปุ่ม {0} ใช้กับคำสั่งอื่นอยู่แล้ว เลือกปุ่มอื่น", "{0} already does something else. Choose another key."), k)); return; }
        EndCapture(k);
    }
    IntPtr Hook(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
    {
        if (msg == 0x0312)
        {
            handled = true;
            switch (w.ToInt32()) { case 1: KeyChange(1); break; case 2: KeyChange(-1); break; case 3: ToggleOverlay(); break; }
        }
        return IntPtr.Zero;
    }
}

// One screen in the "Pin to bottom right" list (the ScreenRow template in Main.xaml shows it)
public class ScreenChoice { public string Name { get; set; } public string Size { get; set; } }

// The model names of the screens ("ASUS VG27AQ") by their device name (\\.\DISPLAY1), from the display settings of Windows.
// Empty when Windows does not tell it; the list then shows only the number and the size.
static class ScreenNames
{
    [StructLayout(LayoutKind.Sequential)] struct Luid { public uint Low; public int High; }
    [StructLayout(LayoutKind.Sequential)] struct PathSource { public Luid Adapter; public uint Id; public uint Mode; public uint Flags; }
    [StructLayout(LayoutKind.Sequential)] struct PathTarget { public Luid Adapter; public uint Id; public uint Mode; public uint Tech; public uint Rotation; public uint Scaling; public uint RateN; public uint RateD; public uint ScanLine; public int Available; public uint Flags; }
    [StructLayout(LayoutKind.Sequential)] struct PathInfo { public PathSource Source; public PathTarget Target; public uint Flags; }
    [StructLayout(LayoutKind.Sequential, Size = 64)] struct ModeInfo { public uint Type; }
    [StructLayout(LayoutKind.Sequential)] struct Header { public uint Type; public uint Size; public Luid Adapter; public uint Id; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct SourceName { public Header H; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Gdi; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct TargetName
    {
        public Header H; public uint Flags; public uint Tech; public ushort Maker; public ushort Product; public uint Connector;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string Friendly;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Path;
    }
    [DllImport("user32.dll")] static extern int GetDisplayConfigBufferSizes(uint flags, out uint paths, out uint modes);
    [DllImport("user32.dll")] static extern int QueryDisplayConfig(uint flags, ref uint paths, [Out] PathInfo[] p, ref uint modes, [Out] ModeInfo[] m, IntPtr topology);
    [DllImport("user32.dll")] static extern int DisplayConfigGetDeviceInfo(ref SourceName s);
    [DllImport("user32.dll")] static extern int DisplayConfigGetDeviceInfo(ref TargetName t);

    public static Dictionary<string, string> Get()
    {
        var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            uint np, nm;
            if (GetDisplayConfigBufferSizes(2, out np, out nm) != 0) return names; // 2: only the screens in use
            var paths = new PathInfo[np]; var modes = new ModeInfo[nm];
            if (QueryDisplayConfig(2, ref np, paths, ref nm, modes, IntPtr.Zero) != 0) return names;
            for (int i = 0; i < np; i++)
            {
                var s = new SourceName(); s.H.Type = 1; s.H.Size = (uint)Marshal.SizeOf(typeof(SourceName)); s.H.Adapter = paths[i].Source.Adapter; s.H.Id = paths[i].Source.Id;
                var t = new TargetName(); t.H.Type = 2; t.H.Size = (uint)Marshal.SizeOf(typeof(TargetName)); t.H.Adapter = paths[i].Target.Adapter; t.H.Id = paths[i].Target.Id;
                if (DisplayConfigGetDeviceInfo(ref s) != 0 || DisplayConfigGetDeviceInfo(ref t) != 0) continue;
                if (!string.IsNullOrEmpty(s.Gdi) && !string.IsNullOrEmpty(t.Friendly) && !names.ContainsKey(s.Gdi)) names[s.Gdi] = t.Friendly.Trim();
            }
        }
        catch (Exception) { }
        return names;
    }
}
