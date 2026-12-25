using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Media.Imaging;

// The logo and the icon of a game belong to the owner of the game, so the program does not carry them.
// The first time, it copies them from the player's own Steam (or from the Steam store) into the data folder.
// Without them the game shows its name as text.
public static class GameArt
{
    static readonly string dir = Path.Combine(Store.Dir, "art");
    static readonly Dictionary<string, BitmapSource> loaded = new Dictionary<string, BitmapSource>();
    public static string LogoFile(string id) { return Path.Combine(dir, id + "-logo.png"); }
    static string IconFile(string id) { return Path.Combine(dir, id + "-icon.png"); }

    public static BitmapSource Logo(string id) { return Load(LogoFile(id)); }
    public static BitmapSource Icon(string id) { return Load(IconFile(id)); }
    public static void Forget() { lock (loaded) loaded.Clear(); }
    public static BitmapSource Load(string file)
    {
        lock (loaded)
        {
            BitmapSource b;
            if (loaded.TryGetValue(file, out b)) return b;
            b = null;
            try
            {
                if (File.Exists(file))
                {
                    var i = new BitmapImage();
                    i.BeginInit(); i.CacheOption = BitmapCacheOption.OnLoad; i.UriSource = new Uri(file); i.EndInit(); i.Freeze();
                    b = i;
                }
            }
            catch (Exception) { b = null; } // a broken file: the name shows as text
            loaded[file] = b;
            return b;
        }
    }

    // Background thread. True when something new was saved.
    public static bool FetchAll()
    {
        bool any = false;
        foreach (var g in GameInfo.All) any |= Fetch(g);
        return any;
    }
    // One game. Its lock: the start of the program and a download in the list can want the same files at the same time.
    public static bool Fetch(GameInfo g)
    {
        bool any = false;
        lock (g)
        {
            if (g.Id == "minecraft" && !File.Exists(IconFile(g.Id))) // from its launcher on this computer
            {
                byte[] raw = LauncherIcon();
                try { if (raw != null) Directory.CreateDirectory(dir); } catch (Exception) { return any; }
                if (raw != null && Save(raw, IconFile(g.Id), true)) any = true;
            }
            if (string.IsNullOrEmpty(g.SteamId)) return any;
            try { Directory.CreateDirectory(dir); } catch (Exception) { return any; }
            if (!File.Exists(LogoFile(g.Id)))
            {
                byte[] raw = Local(g.SteamId, "logo.png") ?? Download("https://cdn.cloudflare.steamstatic.com/steam/apps/" + g.SteamId + "/logo.png");
                if (raw != null && Save(raw, LogoFile(g.Id), false)) any = true;
            }
            if (!File.Exists(IconFile(g.Id)))
            {
                byte[] raw = LocalIcon(g.SteamId);
                if (raw == null && !string.IsNullOrEmpty(g.IconHash)) raw = Download("https://cdn.cloudflare.steamstatic.com/steamcommunity/public/images/apps/" + g.SteamId + "/" + g.IconHash + ".jpg");
                if (raw != null && Save(raw, IconFile(g.Id), true)) any = true;
            }
        }
        return any;
    }
    static byte[] LauncherIcon()
    {
        foreach (string at in Library.StoreApps("Microsoft.4297127D64EC6_").Concat(Library.StoreApps("Microsoft.MinecraftUWP_")))
            try
            {
                var f = Directory.GetFiles(at, "*Logo*.png", SearchOption.AllDirectories).Where(x => Regex.IsMatch(Path.GetFileName(x), @"^(SmallLogo|Square44x44Logo|Logo)\..*targetsize-\d+", RegexOptions.IgnoreCase) && x.IndexOf("contrast", StringComparison.OrdinalIgnoreCase) < 0)
                    .OrderByDescending(x => new FileInfo(x).Length).FirstOrDefault();
                if (f != null) return File.ReadAllBytes(f);
            }
            catch (Exception) { } // not readable: the plain picture shows
        return null;
    }
    static string Cache(string appId)
    {
        string steam = Library.SteamPath();
        return steam == null ? null : Path.Combine(steam, "appcache", "librarycache", appId);
    }
    // The library images of Steam: <appid>\logo.png, or <appid>\<some folder>\logo.png in newer versions
    static byte[] Local(string appId, string name)
    {
        try
        {
            string c = Cache(appId);
            if (c == null || !Directory.Exists(c)) return null;
            var f = new DirectoryInfo(c).GetFiles(name, SearchOption.AllDirectories).OrderByDescending(x => x.LastWriteTimeUtc).FirstOrDefault();
            return f == null ? null : File.ReadAllBytes(f.FullName);
        }
        catch (Exception) { return null; }
    }
    // The small icon is <appid>\<40 hex digits>.jpg
    static byte[] LocalIcon(string appId)
    {
        try
        {
            string c = Cache(appId);
            if (c == null || !Directory.Exists(c)) return null;
            var f = new DirectoryInfo(c).GetFiles("*.jpg").FirstOrDefault(x => Regex.IsMatch(x.Name, "^[0-9a-f]{40}\\.jpg$"));
            return f == null ? null : File.ReadAllBytes(f.FullName);
        }
        catch (Exception) { return null; }
    }
    public static byte[] Download(string url)
    {
        if ((Environment.GetEnvironmentVariable("GAMECOUNTING_STEAM") ?? Environment.GetEnvironmentVariable("DEATHCOUNT_STEAM")) != null) return null; // the tests stay offline
        try
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var r = (HttpWebRequest)WebRequest.Create(url);
            r.Timeout = 10000; r.ReadWriteTimeout = 10000; r.UserAgent = "GameCounting";
            using (var resp = (HttpWebResponse)r.GetResponse())
            using (var s = resp.GetResponseStream())
            using (var m = new MemoryStream())
            {
                s.CopyTo(m);
                return m.Length > 0 && m.Length < 8 * 1024 * 1024 ? m.ToArray() : null;
            }
        }
        catch (Exception) { return null; } // offline or not there
    }
    // The logo loses its empty edges; the icon becomes 32 x 32. Written to a new file first, so a half file never shows.
    static bool Save(byte[] raw, string file, bool icon)
    {
        try
        {
            using (var m = new MemoryStream(raw))
            using (var src = new Bitmap(m))
            using (var outImg = icon ? Resize(src, 32) : Trim(src))
            {
                string tmp = file + ".new";
                outImg.Save(tmp, ImageFormat.Png);
                if (File.Exists(file)) File.Delete(file);
                File.Move(tmp, file);
                return true;
            }
        }
        catch (Exception) { return false; }
    }
    static Bitmap Resize(Bitmap src, int size)
    {
        var b = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(b)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.DrawImage(src, 0, 0, size, size); }
        return b;
    }
    static Bitmap Trim(Bitmap src)
    {
        var all = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(all)) g.DrawImage(src, 0, 0, src.Width, src.Height);
        var d = all.LockBits(new Rectangle(0, 0, all.Width, all.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var px = new byte[d.Stride * d.Height];
        System.Runtime.InteropServices.Marshal.Copy(d.Scan0, px, 0, px.Length);
        all.UnlockBits(d);
        int l = all.Width, t = all.Height, r = -1, b = -1;
        for (int y = 0; y < all.Height; y++)
            for (int x = 0; x < all.Width; x++)
                if (px[y * d.Stride + x * 4 + 3] > 8) { if (x < l) l = x; if (x > r) r = x; if (y < t) t = y; if (y > b) b = y; }
        if (r < 0) return all; // all empty: keep it as it is
        var cut = all.Clone(new Rectangle(l, t, r - l + 1, b - t + 1), PixelFormat.Format32bppArgb);
        all.Dispose();
        return cut;
    }
}
