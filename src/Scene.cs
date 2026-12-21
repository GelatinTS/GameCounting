using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

// Themes v2 by Art for the 8 newer games. Each game has a drawing in Scenes.xaml (made from the drawings of Art; the same
// drawings are in overlay.html for OBS) and the places below, in pixels of the 340 x 460 card and of the 300 x 124 banner.
// A y is the baseline of the text, like in the mockup. The OBS page gets this table in /state, so it uses the same places.
public class Look
{
    public string id;
    public string font, ink, glow; public bool bold = true; public double skew; // the number: font, colour, its light (or null) and its slant
    public double nx = 170, ny, ns, tx = 170, ty; public string today; public bool todayBold; // card: number (middle, baseline, size) and the line of today
    public double btnTop, btnH = 46, btnSide = 20;                                      // card: the two buttons
    public double lx, lb, lw, lh; public bool lmid;                                     // card: the logo (left or middle x, bottom, largest width and height)
    public bool textMark;                                                               // the name is drawn as text (no logo on Steam)
    public double bx, by, bs, bty; public bool bfix;                                    // banner: number and today; bfix: the number stays at bx without the art
    public double blx, blb, blw, blh; public bool blmid, nameLeft;                      // banner: the logo; nameLeft: it is under the art at the left
    public bool art;                                                                    // the banner has a picture at the left
    public string head;                                                                 // the colour of the title bar text when Text is dark (the light theme)
    // Deep, Line, Text, Dim, Acc, Btn, Edge, Main, MainText, Second, SecondText, Rim, BannerHead, BannerDim, BannerLine, NoticeEdge, NoticeYes, NoticeNo, NoticeNoText, Bg
    internal string[] colors;
    internal string titleFont, numFont, bigFont, lineFont, shape; internal double titleSize = 16, btnRadius, edge, shapeW = 1.3; internal bool rivets, semi;
    // for the OBS page
    public string headBg { get { return colors[12]; } }
    public string titleKey { get { return titleFont; } }
    public string lineKey { get { return lineFont; } }

    static readonly string[] Keys = { "Deep", "Line", "Text", "Dim", "Acc", "Btn", "Edge", "Main", "MainText", "Second", "SecondText", "Rim", "BannerHead", "BannerDim", "BannerLine",
        "NoticeEdge", "NoticeYes", "NoticeNo", "NoticeNoText", "Bg" };

    public static readonly Look[] All =
    {
        new Look { id = "nightreign", font = "caps", ink = "#EEF4FF", ny = 232, ns = 84, ty = 266, today = "#A9BBD8", btnTop = 352, lx = 20, lb = 444, lw = 170, lh = 30,
            bx = 180, by = 70, bs = 40, bty = 92, blx = 14, blb = 100, blw = 72, blh = 14, nameLeft = true, art = true,
            titleFont = "caps", numFont = "caps", bigFont = "caps", lineFont = "serif", titleSize = 14, edge = 1,
            colors = new[] { "#050914", "#2C3D63", "#DBE6FA", "#A9BBD8", "#7FA9E6", "#13234A", "#9CC0F2", "#247FA9E6", "#E8F0FF", "#247FA9E6", "#E8F0FF", "#4A6290",
                "#8C000000", "#A9BBD8", "#667FA9E6", "#7FA9E6", "#1C2F5A", "#0D1730", "#E8F0FF", "#070C1A" } },
        new Look { id = "hades2", font = "caps", ink = "#C9FFF0", glow = "#2FD6A8", ny = 222, ns = 92, ty = 256, today = "#A9D9CC", btnTop = 292, lx = 170, lb = 448, lw = 150, lh = 58, lmid = true,
            bx = 196, by = 74, bs = 42, bty = 96, blx = 52, blb = 100, blw = 86, blh = 64, blmid = true, nameLeft = true,
            titleFont = "caps", numFont = "caps", bigFont = "caps", lineFont = "serif", titleSize = 14, btnRadius = 23, edge = 1.4,
            colors = new[] { "#0C0616", "#3D2A55", "#D9F5EE", "#A9D9CC", "#5FE0C0", "#1B0F2C", "#5FE0C0", "#1B0F2C", "#D9F5EE", "#1B0F2C", "#D9F5EE", "#4A8A7C",
                "#8C000000", "#A9D9CC", "#665FE0C0", "#5FE0C0", "#1B0F2C", "#1B0F2C", "#D9F5EE", "#140A22" } },
        new Look { id = "liesofp", font = "georgia", ink = "#F1E7D4", ny = 215, ns = 86, ty = 316, today = "#C8B89A", btnTop = 342, btnH = 44, btnSide = 24, lx = 28, lb = 438, lw = 70, lh = 40,
            bx = 186, by = 76, bs = 42, bty = 98, blx = 52, blb = 92, blw = 40, blh = 34, blmid = true, nameLeft = true, art = true,
            titleFont = "georgia", numFont = "georgia", bigFont = "georgia", lineFont = "serif", titleSize = 15.5, btnRadius = 3, edge = 1, rivets = true,
            colors = new[] { "#0E0807", "#5A4630", "#ECE0C8", "#C8B89A", "#C9A46A", "#2A1D14", "#5A3F1C", "brass", "#2A1A0E", "brass", "#2A1A0E", "#8F6B38",
                "#8C000000", "#C8B89A", "#66C9A46A", "#C9A46A", "#3A2A1C", "#2A1D14", "#ECE0C8", "#160D0B" } },
        new Look { id = "wukong", font = "serif", bold = false, ink = "#EFE5CC", nx = 168, ny = 214, ns = 88, ty = 272, today = "#3A332B", btnTop = 346, lx = 22, lb = 446, lw = 180, lh = 30,
            bx = 198, by = 80, bs = 40, bty = 112, bfix = true, blx = 12, blb = 117, blw = 84, blh = 18, nameLeft = true, art = true, head = "#EFE5CC",
            titleFont = "serif", numFont = "serif", bigFont = "serif", lineFont = "serif", btnRadius = 2, semi = true,
            colors = new[] { "#EFE5CC", "#B8A67E", "#2A241C", "#3A332B", "#A8281E", "#D6C6A1", "#17140F", "#17140F", "#EFE5CC", "#17140F", "#EFE5CC", "#8C7A58",
                "#17140F", "#3A332B", "#6617140F", "#17140F", "#17140F", "#D6C6A1", "#17140F", "#E4D6B6" } },
        new Look { id = "sekiro", font = "serif", bold = false, ink = "#F6EFE4", ny = 206, ns = 84, ty = 312, today = "#C7B08A", btnTop = 342, btnH = 50, lx = 20, lb = 444, lw = 160, lh = 34,
            bx = 194, by = 74, bs = 42, bty = 96, blx = 12, blb = 118, blw = 76, blh = 20, nameLeft = true, art = true,
            titleFont = "serif", numFont = "serif", bigFont = "serif", lineFont = "serif", semi = true, shape = "M0,4 H146 L136,0 M0,50 H146", shapeW = 1.2,
            colors = new[] { "#0D0A09", "#4A3A2A", "#ECE2CF", "#C7B08A", "#B5121B", "#211A17", "#C9A25A", "#00000000", "#ECE2CF", "#00000000", "#ECE2CF", "#8A6E3E",
                "#8C000000", "#C7B08A", "#66C9A25A", "#C9A25A", "#3A1416", "#211A17", "#ECE2CF", "#090706" } },
        new Look { id = "darksouls3", font = "caps", ink = "#EBE5DA", ny = 136, ns = 80, ty = 180, today = "#BFB8AC", btnTop = 214, btnH = 42, btnSide = 30, lx = 170, lb = 446, lw = 210, lh = 18, lmid = true,
            bx = 196, by = 70, bs = 40, bty = 97, blx = 196, blb = 117, blw = 130, blh = 12, blmid = true, art = true,
            titleFont = "caps", numFont = "caps", bigFont = "caps", lineFont = "serif", titleSize = 14, edge = 1.2,
            colors = new[] { "#0F0E0D", "#5A544C", "#E9E4DA", "#BFB8AC", "#E8742C", "#2B2825", "#5A544C", "#2B2825", "#E9E4DA", "#2B2825", "#E9E4DA", "#77706A",
                "#8C000000", "#BFB8AC", "#668A8276", "#5A544C", "#3A2A1E", "#2B2825", "#E9E4DA", "#080707" } },
        new Look { id = "nioh3", font = "caps", ink = "#E4F3FF", glow = "#2F8CFF", nx = 186, ny = 214, ns = 86, tx = 186, ty = 250, today = "#A9C4E8", btnTop = 344, textMark = true,
            bx = 176, by = 72, bs = 42, bty = 93, art = true,
            titleFont = "constantia", numFont = "caps", bigFont = "caps", lineFont = "serif", titleSize = 16.5, shape = "M10,0 H136 L146,10 V36 L136,46 H10 L0,36 V10 Z",
            colors = new[] { "#070B1A", "#2A3A66", "#DFE8FA", "#A9C4E8", "#5AB8FF", "#0B1330", "#5AB8FF", "#0B1330", "#E4F3FF", "#0B1330", "#E4F3FF", "#3F6EA8",
                "#8C000000", "#A9C4E8", "#665AB8FF", "#5AB8FF", "#13224D", "#0B1330", "#E4F3FF", "#0A0F24" } },
        new Look { id = "phantombladezero", font = "bahn", ink = "#111112", skew = -12, nx = 161, ny = 198, ns = 100, ty = 234, today = "#4A4A4E", todayBold = true, btnTop = 348, textMark = true,
            bx = 92, by = 78, bs = 46, bty = 102, bfix = true, head = null,
            titleFont = "bahn", numFont = "bahn", bigFont = "bahn", lineFont = "plain", titleSize = 16.5, shape = "M12,0 H146 L134,46 H0 Z",
            colors = new[] { "#161618", "#3A3A3E", "#E6E6E6", "#A0A0A6", "#C4161C", "#232326", "#E6E6E6", "#E6E6E6", "#111111", "#00000000", "#E6E6E6", "#6A6A70",
                "#0B0B0C", "#4A4A4E", "#66111112", "#C4161C", "#C4161C", "#232326", "#E6E6E6", "#0B0B0C" } },
    };
    static readonly Dictionary<string, Look> byId = All.ToDictionary(l => l.id);
    public static Look Of(string id) { Look l; return id != null && byId.TryGetValue(id, out l) ? l : null; }
    public static IEnumerable<string> Ids { get { return All.Select(l => l.id); } }

    // A drawing from Scenes.xaml, or null when the game has no such part
    public static DataTemplate Part(string part, Look l) { return l == null ? null : Application.Current.TryFindResource(part + "-" + l.id) as DataTemplate; }
    // Puts the drawing in c (or nothing). It is made again only when it changes.
    public static void Put(System.Windows.Controls.ContentControl c, string part, Look l, bool on)
    {
        string key = on && l != null ? part + "-" + l.id : null;
        if ((c.Tag as string) == key) return;
        var t = key == null ? null : Part(part, l);
        c.Tag = key; c.Content = t == null ? null : t.LoadContent();
    }
    public static Color C(string hex) { return (Color)ColorConverter.ConvertFromString(hex); }
    // The size of a logo in a box of w x h, and its place: x is its left, or its middle when mid; b is its bottom
    public static void Fit(System.Windows.Controls.Image img, ImageSource src, double x, double b, double w, double h, bool mid, double boxH)
    {
        double a = src != null && src.Height > 0 ? src.Width / src.Height : 4;
        double iw = Math.Min(w, h * a), ih = iw / a;
        img.Source = src; img.Width = iw; img.Height = ih; img.Stretch = Stretch.Fill;
        img.HorizontalAlignment = HorizontalAlignment.Left; img.VerticalAlignment = VerticalAlignment.Top;
        img.Margin = new Thickness(mid ? x - iw / 2 : x, b - ih, 0, 0);
    }

    public static FontFamily Font(string key, Func<string, FontFamily> pack)
    {
        switch (key)
        {
            case "caps": return pack("./fonts/#Cinzel, ./fonts/#Trirong");
            case "serif": return pack("./fonts/#Trirong");
            case "georgia": return pack("Georgia, ./fonts/#Trirong");
            case "constantia": return pack("Constantia, ./fonts/#Trirong");
            case "bahn": return pack("Bahnschrift, ./fonts/#Anuphan");
            default: return pack("./fonts/#Anuphan");
        }
    }

    public void Apply(ResourceDictionary r, Func<string, FontFamily> pack)
    {
        for (int i = 0; i < Keys.Length; i++)
        {
            Brush b;
            if (colors[i] == "brass") // the gold plates of Lies of P
            {
                var g = new LinearGradientBrush(Color.FromRgb(0xE6, 0xC7, 0x8D), Color.FromRgb(0x8F, 0x6B, 0x38), 90);
                g.Freeze(); b = g;
            }
            else b = Theme.Brush(colors[i]);
            r[Keys[i]] = b;
        }
        r["BannerFoot"] = Brushes.Transparent;
        r["UiFont"] = Font("plain", pack); r["TitleFont"] = Font(titleFont, pack); r["NumFont"] = r["SmallNumFont"] = Font(numFont, pack);
        r["BigFont"] = Font(bigFont, pack); r["LineFont"] = Font(lineFont, pack);
        r["TitleWeight"] = r["NumWeight"] = semi ? FontWeights.SemiBold : FontWeights.Bold;
        if (!bold) r["NumWeight"] = FontWeights.SemiBold;
        r["TitleSize"] = titleSize; r["BigSize"] = 20.0; r["BannerText"] = 13.5;
        r["Radius"] = new CornerRadius(3); r["BtnRadius"] = new CornerRadius(btnRadius); r["EdgeW"] = new Thickness(edge);
        r["NoticeEdgeW"] = new Thickness(1);
        r["ShapeOn"] = shape != null ? Visibility.Visible : Visibility.Collapsed; r["BoxOn"] = shape != null ? Visibility.Collapsed : Visibility.Visible; r["ShapeW"] = shapeW;
        if (shape != null) r["BtnShape"] = Geometry.Parse(shape);
        r["Rivets"] = rivets ? Visibility.Visible : Visibility.Collapsed;
    }

    // The top and the height of one line of text, so that its baseline is at the y of the mockup
    public static void Line(FontFamily f, FontWeight w, double size, out double baseline, out double height)
    {
        var t = new FormattedText("0", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(f, FontStyles.Normal, w, FontStretches.Normal), size, Brushes.White, 1.0);
        baseline = t.Baseline; height = t.Height;
    }
}
