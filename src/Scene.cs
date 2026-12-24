using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

// Themes v2 by Art for the newer games. Each game has a drawing in Scenes.xaml (made from the drawings of Art; the same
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
    // The games from v0.26.1: 0 or null = as the older ones
    public int numW, todayW; public double tsize = 16, btoday = 12.5;                   // the weight of the number and of today, the size of today on the card and the banner
    public string stroke, shadowInk; public string[] grad;                              // the number: the line around it, a hard copy behind it, three colours from top to bottom
    public double sw, bsw, sh, bsh, spacing; public bool shadowDown, shadowLine;        // the widths of the line and the way to the copy (card, banner); shadowDown: straight down; shadowLine: the copy has a line too
    public int shrinkAt = 4; public double shrink = 0.8;                                // a longer number is smaller
    public string todayShadow; public bool lineToday, noLogo;                           // a hard shadow of today; the picture line-<id> belongs to today; the name is always drawn
    public double bleft; public string sideInk;                                         // banner style B: where the numbers start, the colour of the small number
    public bool numArt { get { return id == "hollowknight" || stroke != null || shadowInk != null || grad != null; } } // NumArt draws the number
    internal double btnW, btnX2 = 174, btnText = 31; internal int titleW, bigW = 700; internal double bannerText = 13.5; internal string btnShadow; // the drawn buttons plus-/minus-<id>
    // for the OBS page
    public string headBg { get { return colors[12]; } }
    public int titleWeight { get { return titleW; } }
    public double headSize { get { return bannerText; } }
    public string sideDim { get { return colors[13]; } }
    public string sideLine { get { return colors[14]; } }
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
        new Look { id = "hollowknight", font = "caps", numW = 700, ink = "#F4FBFF", glow = "#8FD0EE", ny = 236, ns = 88, ty = 272, today = "#C3DFEE", btnTop = 346, btnW = 146, lx = 170, lb = 451, lw = 150, lh = 46, lmid = true,
            bx = 196, by = 76, bs = 42, bty = 98, blx = 54, blb = 110, blw = 84, blh = 30, blmid = true, nameLeft = true, art = true,
            titleFont = "caps", numFont = "caps", bigFont = "caps", lineFont = "serif", titleSize = 14,
            colors = new[] { "#0A1420", "#2F5870", "#E6F4FB", "#C3DFEE", "#8FD0EE", "#132A3C", "#CFE8F5", "#132A3C", "#F4FBFF", "#132A3C", "#F4FBFF", "#4F7F99",
                "#8C000000", "#C3DFEE", "#668FD0EE", "#8FD0EE", "#1D4560", "#132A3C", "#F4FBFF", "#122B3F" } },
        new Look { id = "celeste", font = "segoe", ink = "#FFF4FB", shadowInk = "#2A1844", sh = 4, bsh = 2.5, numW = 900, ny = 198, ns = 86, ty = 236, today = "#FFE1EE", todayW = 600,
            btnTop = 336, btnH = 44, btnW = 146, btnText = 29, bigW = 900, lx = 170, lb = 452, lw = 140, lh = 58, lmid = true,
            bx = 204, by = 72, bs = 42, bty = 94, blx = 58, blb = 112, blw = 96, blh = 66, blmid = true, nameLeft = true, bleft = 110,
            titleFont = "segoe", numFont = "segoe", bigFont = "segoe", lineFont = "plain", titleSize = 15, titleW = 900, bannerText = 13,
            colors = new[] { "#140F26", "#5A4480", "#FFF1F8", "#E3C6DA", "#FF6F9F", "#2A1D45", "#C9B2FF", "#FF6F9F", "#2A1238", "#2A1D45", "#F2E9FF", "#7A5FA6",
                "#B3140F26", "#FFE1EE", "#66FFE1EE", "#C9B2FF", "#FF6F9F", "#2A1D45", "#F2E9FF", "#1F1838" } },
        new Look { id = "cuphead", font = "arial", ink = "#FBF4E0", stroke = "#17110B", sw = 6.2, bsw = 2.8, shadowInk = "#D42A2F", shadowLine = true, sh = 6, bsh = 3, numW = 900, nx = 166, ny = 222, ns = 88, ty = 270.4, today = "#FBF1D6", todayW = 700, tsize = 15, btoday = 11,
            btnTop = 334, btnH = 44, btnW = 142, btnText = 30.8, bigW = 900, lx = 170, lb = 446, lw = 150, lh = 52, lmid = true, lineToday = true,
            bx = 204, by = 68, bs = 40, bty = 92.4, bfix = true, blx = 66, blb = 104, blw = 106, blh = 56, blmid = true, nameLeft = true, bleft = 122, sideInk = "#17110B",
            titleFont = "arial", numFont = "arial", bigFont = "arial", lineFont = "plain", titleSize = 14.5, titleW = 900, bannerText = 12.5,
            colors = new[] { "#17110B", "#6B5335", "#FBF1D6", "#D9BD86", "#D42A2F", "#3A2A1A", "#8C6E42", "#D42A2F", "#FBF4E0", "#FBF4E0", "#17110B", "#8C6E42",
                "#17110B", "#4A3018", "#6617110B", "#D9BD86", "#D42A2F", "#3A2A1A", "#FBF1D6", "#241A10" } },
        new Look { id = "deadcells", font = "impact", ink = "#FFAB3D", glow = "#FF5A1F", grad = new[] { "#FFF0B8", "#FFAB3D", "#F0441F" }, stroke = "#1A0D10", sw = 5, bsw = 3, numW = 400, ny = 232, ns = 104, ty = 270, today = "#FFE0BD", todayW = 600,
            btnTop = 346, btnW = 146, bigW = 400, textMark = true, noLogo = true,
            bx = 194, by = 76, bs = 46, bty = 98, nameLeft = true, art = true,
            titleFont = "impact", numFont = "impact", bigFont = "impact", lineFont = "plain", titleW = 400,
            colors = new[] { "#0B121D", "#2F4A66", "#FFE9D2", "#D6B89A", "#FF8A4A", "#16273B", "#4FD9CC", "#E2542A", "#FFFFFF", "#16273B", "#D9FFFA", "#3E6A80",
                "#8C000000", "#FFE0BD", "#66FFB36B", "#FFB36B", "#E2542A", "#16273B", "#D9FFFA", "#122036" } },
        new Look { id = "mhwilds", font = "impact", ink = "#F1E4C6", shadowInk = "#120A04", shadowDown = true, sh = 3, bsh = 3, spacing = 1, numW = 400, ny = 214, ns = 94, ty = 246, today = "#E2C99C", todayW = 600,
            btnTop = 318, btnW = 140, btnX2 = 178, btnSide = 22, btnText = 33.1, bigW = 400, lx = 170, lb = 454, lw = 190, lh = 82, lmid = true,
            bx = 200, by = 76, bs = 44, bty = 101, bfix = true, blx = 58, blb = 118, blw = 108, blh = 86, blmid = true, nameLeft = true, bleft = 122,
            titleFont = "caps", numFont = "impact", bigFont = "impact", lineFont = "plain",
            colors = new[] { "#140B05", "#6B4A2C", "#F1E4C6", "#D2B78A", "#C98F52", "#3C2614", "#D6B07A", "#5A3A20", "#F1E4C6", "#3C2614", "#F1E4C6", "#8C6840",
                "#BF140B05", "#E2C99C", "#66D6B07A", "#D6B07A", "#6E4726", "#3C2614", "#F1E4C6", "#2B1C10" } },
        new Look { id = "minecraft", font = "dots", ink = "#FFFFFF", shadowInk = "#2C4A70", sh = 5, bsh = 3, numW = 400, shrinkAt = 3, shrink = 0.75, ny = 174, ns = 80, ty = 206, today = "#FFFFFF", todayW = 700, tsize = 17, btoday = 13, todayShadow = "#2C4A70",
            btnTop = 340, btnW = 146, btnText = 33, bigW = 400, btnShadow = "#3A3A3A", textMark = true, noLogo = true,
            bx = 196, by = 72, bs = 40, bty = 92, art = true,
            titleFont = "terminal", numFont = "dots", bigFont = "terminal", lineFont = "plain", titleSize = 22, titleW = 400, bannerText = 18,
            colors = new[] { "#17191D", "#4A4E57", "#FFFFFF", "#C6C6C6", "#6AA83C", "#3A3D44", "#8B8B8B", "#4D8230", "#FFFFFF", "#5A5A5A", "#FFFFFF", "#7D7D7D",
                "#D11D1F25", "#FFFFFF", "#66FFFFFF", "#8B8B8B", "#4D8230", "#3A3D44", "#FFFFFF", "#24262C" } },
    };
    // The DLC of Cuphead (Heads.cs): the same theme with other colours. It is not in All, because it is not a game of its own.
    static readonly string[] snow = { "#FFF3D2", "#F4FBFB", "#F1DFB4", "#D3E9EC", "#D9BD86", "#8FBCC7", "#E3C98F", "#B4D6DD", "#D42A2F", "#1F6F8F", "#8E1219", "#134A61" };
    static readonly Dictionary<string, Look> byId = All.Concat(new[] { Snowed(All.First(l => l.id == Heads.Game)) }).ToDictionary(l => l.id);
    public static Look Of(string id) { Look l; return id != null && byId.TryGetValue(id, out l) ? l : null; }
    static string Snowed(string s) { for (int i = 0; i < snow.Length; i += 2) s = s.Replace(snow[i], snow[i + 1]).Replace(snow[i].ToLowerInvariant(), snow[i + 1].ToLowerInvariant()); return s; }
    static Look Snowed(Look l)
    {
        l = (Look)l.MemberwiseClone();
        l.id = Heads.Snow; l.shadowInk = Snowed(l.shadowInk); l.colors = l.colors.Select(Snowed).ToArray();
        return l;
    }
    // Scenes.xaml and overlay.html with a second copy of the drawings of Cuphead in the colours of the snow
    public static string SnowXaml(string xaml)
    {
        var copies = System.Text.RegularExpressions.Regex.Matches(xaml, "<DataTemplate x:Key=\"[a-z]+-cuphead\">.*?</DataTemplate>", System.Text.RegularExpressions.RegexOptions.Singleline).Cast<System.Text.RegularExpressions.Match>();
        return xaml.Insert(xaml.LastIndexOf("</ResourceDictionary>"), Snowed(string.Concat(copies.Select(m => m.Value))).Replace("-cuphead\">", "-" + Heads.Snow + "\">"));
    }
    public static string SnowHtml(string html)
    {
        var copies = System.Text.RegularExpressions.Regex.Matches(html, "<svg class=\"s-[a-z]+ [a-z]+-cuphead\".*?</svg>", System.Text.RegularExpressions.RegexOptions.Singleline).Cast<System.Text.RegularExpressions.Match>();
        return html.Replace("<!--/scenes-->", Snowed(string.Concat(copies.Select(m => m.Value))).Replace("-cuphead\"", "-" + Heads.Snow + "\"").Replace("bancuphead", "bansnow") + "<!--/scenes-->");
    }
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
            case "impact": return pack("Impact, ./fonts/#Anuphan");
            case "segoe": return pack("Segoe UI Black, ./fonts/#Anuphan");
            case "arial": return pack("Arial Black, ./fonts/#Anuphan");
            case "dots": return pack("./fonts/#Death Dots, ./fonts/#Anuphan");
            case "terminal": return pack("./fonts/#VT323, ./fonts/#Anuphan");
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
        r["TitleSize"] = titleSize; r["BigSize"] = 20.0; r["BannerText"] = bannerText;
        if (titleW > 0) r["TitleWeight"] = W(titleW);
        if (numW > 0) r["NumWeight"] = W(numW);
        if (btnW > 0) // the drawn buttons: the baseline of their words is btnText px under their top
        {
            double size = id == "minecraft" ? 34 : id == "mhwilds" ? 23 : id == "deadcells" ? 22 : id == Heads.Game || id == Heads.Snow ? 21 : 20, bl, lh;
            Line((FontFamily)r["BigFont"], W(bigW), size, out bl, out lh);
            r["BigSize"] = size; r["BigWeight"] = W(bigW); r["BtnText"] = new Thickness(0, btnText - bl, 0, -60); r["BtnShadow"] = Hard(btnShadow, 2);
        }
        r["Radius"] = new CornerRadius(3); r["BtnRadius"] = new CornerRadius(btnRadius); r["EdgeW"] = new Thickness(edge);
        r["NoticeEdgeW"] = new Thickness(1);
        r["ShapeOn"] = shape != null ? Visibility.Visible : Visibility.Collapsed; r["BoxOn"] = shape != null ? Visibility.Collapsed : Visibility.Visible; r["ShapeW"] = shapeW;
        if (shape != null) r["BtnShape"] = Geometry.Parse(shape);
        r["Rivets"] = rivets ? Visibility.Visible : Visibility.Collapsed;
    }

    public static FontWeight W(int w) { return FontWeight.FromOpenTypeWeight(w); }
    public FontWeight TodayWeight { get { return todayW > 0 ? W(todayW) : todayBold ? FontWeights.SemiBold : FontWeights.Normal; } }
    // A sharp shadow d px to the right and down, or null
    public static System.Windows.Media.Effects.Effect Hard(string color, double d)
    {
        return color == null ? null : new System.Windows.Media.Effects.DropShadowEffect { Color = C(color), Direction = 315, ShadowDepth = d * Math.Sqrt(2), BlurRadius = 0 };
    }

    // The top and the height of one line of text, so that its baseline is at the y of the mockup
    public static void Line(FontFamily f, FontWeight w, double size, out double baseline, out double height)
    {
        var t = new FormattedText("0", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(f, FontStyles.Normal, w, FontStretches.Normal), size, Brushes.White, 1.0);
        baseline = t.Baseline; height = t.Height;
    }
}

// A number with a line around it, a hard copy behind it or a colour that changes from top to bottom (TextBlock has none of these).
// It covers the whole card or banner, and x, y are the middle and the baseline there, like in the mockup.
public class NumArt : FrameworkElement
{
    Look l; string text = ""; double x, y, size, line, away; Brush fill;
    public NumArt() { IsHitTestVisible = false; HorizontalAlignment = HorizontalAlignment.Left; VerticalAlignment = VerticalAlignment.Top; }
    public string Text { set { if (text == value) return; text = value ?? ""; InvalidateVisual(); } }
    public void Put(Look look, string t, double cx, double by, double full, bool banner, Brush ink, FontFamily font)
    {
        l = look; text = t ?? ""; x = cx; y = by; size = full; line = banner ? l.bsw : l.sw; away = banner ? l.bsh : l.sh; fill = ink; family = font;
        RenderTransformOrigin = new Point(cx / Width, (by - full * 0.36) / Height);
        InvalidateVisual();
    }
    FontFamily family;
    protected override void OnRender(DrawingContext d)
    {
        if (l == null || text == "") return;
        double s = size * (text.Length > l.shrinkAt ? l.shrink : 1), wide = 0, up = 0, down = 0;
        var face = new Typeface(family, FontStyles.Normal, Look.W(l.numW), FontStretches.Normal);
        var parts = new List<FormattedText>();
        foreach (char c in text)
        {
            var p = new FormattedText(c.ToString(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, s, Brushes.White, 1.0);
            parts.Add(p); wide += p.WidthIncludingTrailingWhitespace + l.spacing; up = p.Baseline; down = p.Height - p.Baseline;
        }
        var g = new GeometryGroup { FillRule = FillRule.Nonzero }; double at = x - wide / 2;
        foreach (var p in parts) { g.Children.Add(p.BuildGeometry(new Point(at, y - p.Baseline))); at += p.WidthIncludingTrailingWhitespace + l.spacing; }
        g.Freeze();
        Pen pen = l.stroke == null ? null : new Pen(Theme.Brush(l.stroke), line) { LineJoin = l.shadowLine ? PenLineJoin.Round : PenLineJoin.Miter, MiterLimit = 4 };
        if (l.shadowInk != null)
        {
            d.PushTransform(new TranslateTransform(l.shadowDown ? 0 : away, away));
            if (l.shadowLine) d.DrawGeometry(null, pen, g);
            d.DrawGeometry(Theme.Brush(l.shadowInk), null, g); d.Pop();
        }
        if (pen != null) d.DrawGeometry(null, pen, g); // the line is behind the colour, so the digits stay as wide as they are
        Brush b = fill;
        if (l.grad != null)
        {
            var q = new LinearGradientBrush { MappingMode = BrushMappingMode.Absolute, StartPoint = new Point(0, y - up), EndPoint = new Point(0, y + down) };
            for (int i = 0; i < l.grad.Length; i++) q.GradientStops.Add(new GradientStop(Look.C(l.grad[i]), (double)i / (l.grad.Length - 1)));
            b = q;
        }
        d.DrawGeometry(b, null, g);
    }
}
