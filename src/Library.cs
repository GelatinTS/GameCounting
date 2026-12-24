using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Text.RegularExpressions;
using Microsoft.Win32;

// Finds which supported games are on this computer. It only reads: the libraries of Steam, the list of installed programs
// (GOG and others), and the places where a game was seen open before.
public static class Library
{
    // seen: the program file of each game that was open once
    public static HashSet<string> Find(IDictionary<string, string> seen)
    {
        var found = new HashSet<string>();
        foreach (var s in seen) if (File.Exists(s.Value)) found.Add(s.Key);
        string test = Environment.GetEnvironmentVariable("GAMECOUNTING_STEAM") ?? Environment.GetEnvironmentVariable("DEATHCOUNT_STEAM"); // the tests use a made-up Steam folder and nothing else
        string steam = SteamPath();
        if (steam != null) foreach (string lib in Libraries(steam)) foreach (var g in GameInfo.All) if (InSteam(lib, g)) found.Add(g.Id);
        if (test == null) foreach (var g in GameInfo.All) if (!found.Contains(g.Id) && (Installed(g) || g.Id == "minecraft" && Minecraft())) found.Add(g.Id);
        foreach (var g in GameInfo.All) if (found.Contains(g.Id)) foreach (var d in g.Dlc) found.Add(d.Id); // a DLC is in the game
        return found;
    }
    public static string SteamPath()
    {
        string test = Environment.GetEnvironmentVariable("GAMECOUNTING_STEAM") ?? Environment.GetEnvironmentVariable("DEATHCOUNT_STEAM");
        if (test != null) return test;
        try { return Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string; }
        catch (Exception) { return null; }
    }
    static string Read(string path)
    {
        try { return File.Exists(path) ? File.ReadAllText(path) : ""; }
        catch (IOException) { return ""; }
        catch (UnauthorizedAccessException) { return ""; }
    }
    static bool Has(string folder, string exe)
    {
        try { return string.IsNullOrEmpty(exe) ? Directory.Exists(folder) : File.Exists(Path.Combine(folder, exe)); } // no exe in game.json yet: its folder is enough
        catch (ArgumentException) { return false; } // not a path
    }
    static IEnumerable<string> Libraries(string steam)
    {
        yield return steam;
        foreach (Match m in Regex.Matches(Read(Path.Combine(steam, "steamapps", "libraryfolders.vdf")), "\"path\"\\s+\"([^\"]+)\"")) yield return m.Groups[1].Value.Replace(@"\\", @"\");
    }
    static bool InSteam(string lib, GameInfo g)
    {
        if (string.IsNullOrEmpty(g.SteamId)) return false;
        string apps = Path.Combine(lib, "steamapps");
        var m = Regex.Match(Read(Path.Combine(apps, "appmanifest_" + g.SteamId + ".acf")), "\"installdir\"\\s+\"([^\"]+)\"");
        return m.Success && Has(Path.Combine(apps, "common", m.Groups[1].Value), g.Exe);
    }
    // Minecraft is not on Steam: a Microsoft Store app (the game or its launcher), or the folder of Java Edition
    static bool Minecraft()
    {
        return StoreApps("Microsoft.MinecraftUWP_").Count > 0 || StoreApps("Microsoft.4297127D64EC6_").Count > 0
            || Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft", "versions"));
    }
    // The folders of the Store apps of this user whose name starts so
    public static List<string> StoreApps(string start)
    {
        var l = new List<string>();
        try
        {
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages"))
                if (k != null) foreach (string n in k.GetSubKeyNames())
                    if (n.StartsWith(start, StringComparison.OrdinalIgnoreCase))
                        using (var p = k.OpenSubKey(n)) { string at = p == null ? null : p.GetValue("PackageRootFolder") as string; if (!string.IsNullOrEmpty(at)) l.Add(at); }
        }
        catch (SecurityException) { }
        catch (UnauthorizedAccessException) { }
        catch (IOException) { }
        return l;
    }
    static bool Installed(GameInfo g)
    {
        foreach (var hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser })
            foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
                try
                {
                    using (var root = RegistryKey.OpenBaseKey(hive, view))
                    using (var list = root.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"))
                    {
                        if (list == null) continue;
                        foreach (string n in list.GetSubKeyNames())
                            using (var k = list.OpenSubKey(n))
                            {
                                string name = k == null ? null : k.GetValue("DisplayName") as string, at = k == null ? null : k.GetValue("InstallLocation") as string;
                                if (name != null && at != null && !string.IsNullOrEmpty(g.Word) && name.IndexOf(g.Word, StringComparison.OrdinalIgnoreCase) >= 0 && Has(at.Trim('"', ' '), g.Exe)) return true;
                            }
                    }
                }
                catch (SecurityException) { }
                catch (UnauthorizedAccessException) { }
                catch (IOException) { }
        return false;
    }
}

// A supported game, read from games\<id>\game.json (built into the program by build.ps1).
public class GameInfo
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string SteamId { get; set; }
    public string Exe { get; set; }
    public string Word { get; set; } // a word of its name in the list of installed programs
    public string IconHash { get; set; } // the name of its small icon on the Steam store
    public string Count { get; set; } // how it counts by itself: "memory", "save-file" or "screen"
    public ScreenSpot Screen { get; set; } // for "screen": where its death screen shows
    public string Released { get; set; } // yyyy-MM-dd, for the order of the list
    public List<DlcInfo> Dlc { get; set; } // the parts of the game with deaths of their own; they play in the same program file

    public static readonly List<GameInfo> All = Read();
    public static readonly Dictionary<string, string> Owner = Owners(); // the id of a DLC, and the id of its game
    public static GameInfo Of(string id) { return All.Find(g => g.Id == id); }
    public static DlcInfo DlcOf(string id) { string o; return Owner.TryGetValue(id, out o) ? Of(o).Dlc.Find(d => d.Id == id) : null; }
    static Dictionary<string, string> Owners()
    {
        var d = new Dictionary<string, string>();
        foreach (var g in All) foreach (var x in g.Dlc) d[x.Id] = g.Id;
        return d;
    }
    static List<GameInfo> Read()
    {
        var list = new List<GameInfo>();
        var asm = System.Reflection.Assembly.GetExecutingAssembly();
        var json = new System.Web.Script.Serialization.JavaScriptSerializer();
        foreach (string n in asm.GetManifestResourceNames())
            if (n.StartsWith("games/") && n.EndsWith(".json"))
                using (var r = new StreamReader(asm.GetManifestResourceStream(n)))
                {
                    var g = json.Deserialize<GameInfo>(r.ReadToEnd());
                    if (g == null || string.IsNullOrEmpty(g.Id) || string.IsNullOrEmpty(g.Name)) continue;
                    g.Dlc = (g.Dlc ?? new List<DlcInfo>()).FindAll(x => x != null && !string.IsNullOrEmpty(x.Id) && !string.IsNullOrEmpty(x.Name));
                    foreach (var x in g.Dlc) x.Id = g.Id + "-" + x.Id; // "eldenring-erdtree"
                    list.Add(g);
                }
        return list;
    }
}

public class DlcInfo
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Released { get; set; } // yyyy-MM-dd
}
