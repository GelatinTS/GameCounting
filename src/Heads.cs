using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;

// The heads of the characters in the Cuphead theme: Cuphead and Mugman, or Ms. Chalice in the DLC (which also turns to snow).
// The characters belong to Studio MDHR, so no picture of them is in this program or its source. Once, while the game is downloaded in the list, the program
// loads two store pictures from Steam and cuts the heads out of them into the same folder as the logos. When that is not possible
// (offline, or Steam changed a picture), or when the switch in the settings is off, the theme is the one without characters.
public class Head { public string src; public double x, y, w, h, rot; } // x: middle, y: bottom, rot: degrees around that point

public static class Heads
{
    public const string Game = "cuphead", Snow = "cuphead-snow"; // Snow: the look of the DLC (Scene.cs)
    public static readonly string[] Names = { "cup", "mug", "chalice" };
    public static bool On = true; // the switch in the settings
    public static string FileOf(string name) { return GameArt.LogoFile(Game).Replace("-logo.png", "-head-" + name + ".png"); }

    public static bool For(Game g) { return On && g.Base == Game && (g.IsDlc ? Has("chalice") : Has("cup") && Has("mug")); }
    static bool Has(string name) { return GameArt.Load(FileOf(name)) != null; }
    static Head Make(string name, double x, double y, double w, double rot)
    {
        var p = GameArt.Load(FileOf(name));
        return new Head { src = name, x = x, y = y, w = w, h = w * p.PixelHeight / p.PixelWidth, rot = rot };
    }

    // The card: over the number. A number of 5 digits is smaller, so the heads come down with it.
    public static List<Head> Card(Game g, int digits)
    {
        var l = new List<Head>();
        if (!For(g)) return l;
        double y = digits > 4 ? 172 : 160;
        if (g.IsDlc) l.Add(Make("chalice", 170, y + 2, 102, 0));
        else { l.Add(Make("cup", 110, y, 124, -4)); l.Add(Make("mug", 230, y, 112, 4)); }
        return l;
    }

    // The place of the logo on the banner when the heads are there: a little smaller, so they have room
    public static readonly double[] Logo = { 62, 100, 92, 50 };
    // The banner: beside the number. Empty when there is no room (style B with the name and today) or when Picture is off.
    public static List<Head> Banner(Look l, Game g, string style, bool showName, bool showTotal, bool showToday, bool showArt)
    {
        var o = new List<Head>();
        if (l == null || !showArt || !For(g)) return o;
        bool b = style == "B", five = showTotal && g.Total > 9999;
        double x = b ? ((showName ? l.bleft : 12) + (showToday ? 230 : 292)) / 2 : l.bx, y = b ? 62 + l.bs * 0.33 - l.by : 0; // the middle of the number, and how much lower it is
        double away = five ? 75 : 63, w = five ? 36 : 44;
        if (g.IsDlc) o.Add(Make("chalice", x - away, 82 + y, w, -6));
        else { o.Add(Make("cup", x - away, 80 + y, w + 2, -6)); o.Add(Make("mug", x + away, 80 + y, w, 6)); }
        if (o.Any(h => h.x - h.w / 2 < (showName ? 108 : 4) || h.x + h.w / 2 > (b && showToday ? 226 : 299))) o.Clear();
        return o;
    }

    // Puts the heads in c. They are made again only when something changes.
    public static void Put(System.Windows.Controls.Canvas c, List<Head> heads)
    {
        string key = string.Join("|", heads.Select(h => h.src + h.x + "," + h.y + "," + h.w));
        if ((c.Tag as string ?? "") == key) return;
        c.Tag = key; c.Children.Clear();
        foreach (var h in heads)
        {
            var i = new System.Windows.Controls.Image { Source = GameArt.Load(FileOf(h.src)), Width = h.w, Height = h.h, Stretch = System.Windows.Media.Stretch.Fill,
                RenderTransformOrigin = new System.Windows.Point(0.5, 1), RenderTransform = new System.Windows.Media.RotateTransform(h.rot) };
            System.Windows.Media.RenderOptions.SetBitmapScalingMode(i, System.Windows.Media.BitmapScalingMode.HighQuality);
            System.Windows.Controls.Canvas.SetLeft(i, h.x - h.w / 2); System.Windows.Controls.Canvas.SetTop(i, h.y - h.h);
            c.Children.Add(i);
        }
    }

    // ---- making the pictures ----
    // The places below fit these two pictures only, so another picture (another SHA-256) is not used.
    const string MainUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/268910/library_600x900_2x.jpg", MainSum = "68c582698706f01628d53b03e19c501df53bc8a4f8a0f9700339f5f751663a56";
    const string DlcUrl = "https://cdn.cloudflare.steamstatic.com/steam/apps/1117850/capsule_616x353.jpg", DlcSum = "edcfc3c56c793face84d3e25ed389ed24871857de6bc996a685213db7e2c084f";

    static readonly object making = new object();
    // Background thread. True when something new was saved. step: how far it is, 0 to 1.
    public static bool Fetch(Action<double> step)
    {
        lock (making) return Make(step);
    }
    static bool Make(Action<double> step)
    {
        bool any = false;
        try
        {
            if (!File.Exists(FileOf("cup")) || !File.Exists(FileOf("mug")))
            {
                byte[] raw = Source(MainUrl, MainSum);
                step(0.15);
                if (raw != null) { Save(Cup(raw), "cup"); step(0.4); Save(Mug(raw), "mug"); any = true; }
            }
            step(0.65);
            if (!File.Exists(FileOf("chalice")))
            {
                byte[] raw = Source(DlcUrl, DlcSum);
                step(0.8);
                if (raw != null) { Save(Chalice(raw), "chalice"); any = true; }
            }
        }
        catch (Exception) { } // the theme stays without characters
        return any;
    }
    static byte[] Source(string url, string sum)
    {
        byte[] raw = GameArt.Download(url);
        if (raw == null) return null;
        using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(raw)).Replace("-", "").ToLowerInvariant() == sum ? raw : null;
    }
    static void Save(Bitmap b, string name)
    {
        string file = FileOf(name), tmp = file + ".new";
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        using (b) b.Save(tmp, ImageFormat.Png);
        if (File.Exists(file)) File.Delete(file);
        File.Move(tmp, file);
    }

    // Places in the store pictures: x, y, x, y ... The lines were drawn on enlarged copies (At turns them back).
    static double[] At(double x0, double y0, double x1, double y1, double by, params double[] p) { return p.Select((v, i) => i % 2 == 0 ? x0 + (v - x1) / by : y0 + (v - y1) / by).ToArray(); }
    static double[] A(params double[] p) { return At(90, 440, 0, 0, 3, p); }
    static double[] C(params double[] p) { return At(290, 50, 760, 505, 4, p); }
    static readonly Color White = Color.FromArgb(255, 255, 255), Gold = Color.FromArgb(251, 186, 80);
    static Bitmap Cup(byte[] raw)
    {
        return Build(raw, new Rectangle(85, 440, 230, 180), 8, false, A(655, 200, 655, 70, 450, 80, 320, 130, 250, 25, 35, 90, 90, 235, 175, 212),
            A(183, 243, 198, 290, 223, 338, 262, 382, 310, 408, 365, 426, 415, 431, 470, 425, 520, 410, 565, 382, 605, 335, 628, 280, 636, 235),
            A(205, 285, 150, 300, 150, 400, 205, 397, 232, 395, 255, 385, 285, 360), 55 / 3.0, 4, White);
    }
    static Bitmap Mug(byte[] raw)
    {
        return Build(raw, new Rectangle(295, 440, 220, 180), 8, false, A(650, 300, 645, 170, 730, 60, 850, 60, 1010, 115, 1120, 40, 1200, 90, 1190, 160, 1130, 205),
            A(1115, 235, 1097, 290, 1070, 345, 1035, 393, 990, 425, 940, 443, 890, 447, 840, 440, 790, 418, 750, 385, 718, 345, 700, 308),
            A(1100, 285, 1158, 300, 1156, 410, 1098, 410, 1072, 408, 1050, 395, 1025, 370), 55 / 3.0, 4, White);
    }
    static Bitmap Chalice(byte[] raw)
    {
        return Build(raw, new Rectangle(290, 50, 130, 120), 12, true, C(790, 900, 785, 740, 990, 560, 1000, 530, 1090, 530, 1100, 620, 1215, 620, 1218, 720, 1206, 735),
            C(1171, 787, 1161, 807, 1149, 828, 1132, 861, 1106, 894, 1066, 925, 1012, 943, 960, 943, 915, 926, 892, 902, 880, 881, 858, 874, 838, 860, 822, 843, 811, 822),
            null, 8, 1.3, Gold);
    }

    // Cuts one head out: box z times larger in flat colours, inside poly and the smooth line chin, with that line drawn and
    // the handle (a tube along bezier curves) that a hand hides in the picture. The result is half of that size.
    static Bitmap Build(byte[] raw, Rectangle box, int z, bool chalice, double[] poly, double[] chin, double[] handle, double w, double line, Color handleColor)
    {
        int W = box.Width * z, H = box.Height * z;
        var a = new float[3][];
        using (var m = new MemoryStream(raw))
        using (var src = new Bitmap(m))
        using (var cut = src.Clone(box, PixelFormat.Format24bppRgb))
        {
            var d = cut.LockBits(new Rectangle(0, 0, cut.Width, cut.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            var px = new byte[d.Stride * d.Height]; Marshal.Copy(d.Scan0, px, 0, px.Length); cut.UnlockBits(d);
            for (int c = 0; c < 3; c++) // red, green, blue
            {
                var p = new float[box.Width * box.Height];
                for (int y = 0; y < box.Height; y++) for (int x = 0; x < box.Width; x++) p[y * box.Width + x] = px[y * d.Stride + x * 3 + 2 - c];
                a[c] = Blur(Resample(p, box.Width, box.Height, W, H, false), W, H, z * 0.45);
            }
        }
        double[] cv = Curve(Scale(chin, box, z));
        bool[] inside = Fill(Scale(poly, box, z).Concat(cv).ToArray(), W, H);
        Color ink = chalice ? Color.FromArgb(66, 48, 80) : Color.FromArgb(30, 28, 28);
        var o = new int[W * H]; // ARGB
        if (handle != null)
        {
            var path = Bezier(Scale(handle, box, z));
            Discs(o, W, H, path, w * z / 2, ink); Discs(o, W, H, path, w * z / 2 - line * z, handleColor);
        }
        for (int i = 0; i < o.Length; i++)
        {
            if (!inside[i]) continue;
            Color c;
            if (Flat(a[0][i], a[1][i], a[2][i], chalice, ink, out c)) o[i] = c.ToArgb();
        }
        var fine = new List<double>();
        for (int i = 0; i + 3 < cv.Length; i += 2) for (int t = 0; t < 8; t++) { fine.Add(cv[i] + (cv[i + 2] - cv[i]) * t / 7.0); fine.Add(cv[i + 1] + (cv[i + 3] - cv[i + 1]) * t / 7.0); }
        Discs(o, W, H, fine.ToArray(), line * z / 2, ink);
        return Half(o, W, H);
    }
    // The flat colour of a point; false: it is the background
    static bool Flat(double r, double g, double b, bool chalice, Color ink, out Color c)
    {
        double v = Math.Max(r, Math.Max(g, b)), sat = (v - Math.Min(r, Math.Min(g, b))) / Math.Max(v, 1), gr = g / Math.Max(r, 1);
        bool back, dark;
        if (chalice)
        {
            back = g > r + 14 && g > b + 8 && v > 150; dark = v < 185 && sat < 0.6;
            c = sat < 0.16 ? White : sat < 0.5 ? Color.FromArgb(247, 239, 170) : sat > 0.5 && gr < 0.55 ? Color.FromArgb(203, 74, 66) : Gold;
        }
        else
        {
            back = g > b * 1.9 && r > 60 && gr > 0.62 && v > 125; dark = v < 125 || gr > 0.45 && r > b && sat >= 0.24;
            c = sat < 0.24 ? White : b > r ? Color.FromArgb(99, 160, 193) : Color.FromArgb(223, 66, 24);
            if (v >= 125 && back) return false;
        }
        if (dark) { c = ink; return true; }
        return !back;
    }
    static double[] Scale(double[] p, Rectangle box, int z) { return p.Select((v, i) => (v - (i % 2 == 0 ? box.X : box.Y)) * z).ToArray(); }
    // A smooth line through all points (Catmull-Rom)
    static double[] Curve(double[] p)
    {
        int n = p.Length / 2; var o = new List<double>();
        for (int i = 0; i < n - 1; i++)
            for (int s = 0; s < 24; s++)
                for (int k = 0; k < 2; k++)
                {
                    double t = s / 24.0, a = p[Math.Max(i - 1, 0) * 2 + k], b = p[i * 2 + k], c = p[(i + 1) * 2 + k], d = p[Math.Min(i + 2, n - 1) * 2 + k];
                    o.Add(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t));
                }
        o.Add(p[2 * n - 2]); o.Add(p[2 * n - 1]);
        return o.ToArray();
    }
    static double[] Bezier(double[] p)
    {
        var o = new List<double>();
        for (int k = 0; k + 7 < p.Length; k += 6)
            for (int s = 0; s < 160; s++)
                for (int c = 0; c < 2; c++)
                {
                    double t = s / 159.0, u = 1 - t;
                    o.Add(u * u * u * p[k + c] + 3 * t * u * u * p[k + 2 + c] + 3 * t * t * u * p[k + 4 + c] + t * t * t * p[k + 6 + c]);
                }
        return o.ToArray();
    }
    static bool[] Fill(double[] p, int W, int H)
    {
        var o = new bool[W * H]; int n = p.Length / 2; var xs = new List<double>();
        for (int y = 0; y < H; y++)
        {
            xs.Clear();
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                double yi = p[i * 2 + 1], yj = p[j * 2 + 1];
                if ((yi > y) != (yj > y)) xs.Add(p[i * 2] + (y - yi) * (p[j * 2] - p[i * 2]) / (yj - yi));
            }
            xs.Sort();
            for (int i = 0; i + 1 < xs.Count; i += 2)
                for (int x = Math.Max(0, (int)Math.Ceiling(xs[i])); x <= Math.Min(W - 1, (int)Math.Floor(xs[i + 1])); x++) o[y * W + x] = true;
        }
        return o;
    }
    static void Discs(int[] o, int W, int H, double[] p, double r, Color c)
    {
        int argb = c.ToArgb();
        for (int i = 0; i < p.Length; i += 2)
            for (int y = Math.Max(0, (int)Math.Ceiling(p[i + 1] - r)); y <= Math.Min(H - 1, (int)Math.Floor(p[i + 1] + r)); y++)
            {
                double half = Math.Sqrt(Math.Max(0, r * r - (y - p[i + 1]) * (y - p[i + 1])));
                for (int x = Math.Max(0, (int)Math.Ceiling(p[i] - half)); x <= Math.Min(W - 1, (int)Math.Floor(p[i] + half)); x++) o[y * W + x] = argb;
            }
    }
    // Without its empty edges, at half the size
    static Bitmap Half(int[] o, int W, int H)
    {
        int l = W, t = H, r = -1, b = -1;
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) if (o[y * W + x] != 0) { if (x < l) l = x; if (x > r) r = x; if (y < t) t = y; if (y > b) b = y; }
        int w = r - l + 1, h = b - t + 1, w2 = w / 2, h2 = h / 2;
        var ch = new float[4][]; // blue, green, red, alpha; the colours count only where there is something
        for (int c = 0; c < 4; c++)
        {
            var p = new float[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) p[y * w + x] = (o[(y + t) * W + x + l] >> (8 * c)) & 255;
            ch[c] = Resample(p, w, h, w2, h2, true);
        }
        var bmp = new Bitmap(w2, h2, PixelFormat.Format32bppArgb);
        var d = bmp.LockBits(new Rectangle(0, 0, w2, h2), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        var px = new byte[d.Stride * h2];
        for (int y = 0; y < h2; y++)
            for (int x = 0; x < w2; x++)
            {
                double alpha = Math.Round(ch[3][y * w2 + x]);
                if (alpha < 1) continue;
                for (int c = 0; c < 3; c++) px[y * d.Stride + x * 4 + c] = (byte)Math.Max(0, Math.Min(255, Math.Round(ch[c][y * w2 + x] * 255 / alpha)));
                px[y * d.Stride + x * 4 + 3] = (byte)alpha;
            }
        Marshal.Copy(px, 0, d.Scan0, px.Length); bmp.UnlockBits(d);
        return bmp;
    }
    static float[] Blur(float[] p, int w, int h, double sigma)
    {
        int n = (int)Math.Ceiling(sigma * 3); var k = new double[2 * n + 1]; double sum = 0;
        for (int i = -n; i <= n; i++) sum += k[i + n] = Math.Exp(-i * i / (2 * sigma * sigma));
        for (int pass = 0; pass < 2; pass++)
        {
            var o = new float[p.Length];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    double v = 0;
                    for (int i = -n; i <= n; i++) v += k[i + n] * (pass == 0 ? p[y * w + Math.Max(0, Math.Min(w - 1, x + i))] : p[Math.Max(0, Math.Min(h - 1, y + i)) * w + x]);
                    o[y * w + x] = (float)(v / sum);
                }
            p = o;
        }
        return p;
    }
    // A new size, first in x and then in y: bicubic to enlarge, Lanczos to make it smaller
    static float[] Resample(float[] p, int w, int h, int w2, int h2, bool lanczos)
    {
        return Turned(Turned(p, w, h, w2, lanczos), h, w2, h2, lanczos);
    }
    // Rows of w points become rows of w2 points, and x and y change places
    static float[] Turned(float[] p, int w, int h, int w2, bool lanczos)
    {
        var o = new float[w2 * h]; double by = (double)w / w2, wide = Math.Max(1, by), reach = (lanczos ? 3 : 2) * wide;
        for (int x = 0; x < w2; x++)
        {
            double mid = (x + 0.5) * by; int from = Math.Max(0, (int)Math.Floor(mid - reach)), to = Math.Min(w - 1, (int)Math.Ceiling(mid + reach));
            var k = new double[to - from + 1]; double sum = 0;
            for (int i = from; i <= to; i++) sum += k[i - from] = Weight((i + 0.5 - mid) / wide, lanczos);
            for (int y = 0; y < h; y++)
            {
                double v = 0;
                for (int i = from; i <= to; i++) v += k[i - from] * p[y * w + i];
                o[x * h + y] = (float)Math.Max(0, Math.Min(255, v / sum));
            }
        }
        return o;
    }
    static double Weight(double x, bool lanczos)
    {
        x = Math.Abs(x);
        if (lanczos) return x < 1e-9 ? 1 : x >= 3 ? 0 : 3 * Math.Sin(Math.PI * x) * Math.Sin(Math.PI * x / 3) / (Math.PI * Math.PI * x * x);
        return x < 1 ? (1.5 * x - 2.5) * x * x + 1 : x < 2 ? ((-0.5 * x + 2.5) * x - 4) * x + 2 : 0;
    }
}
