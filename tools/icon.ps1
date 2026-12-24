# Draws the program icon (game controller with a blue screen showing + and -, and two antennas; white with a dark outline)
# in every size and writes app.ico and art/app-icon.png
param([string]$Src = "$PSScriptRoot\..\src\assets")
Add-Type -AssemblyName PresentationCore,PresentationFramework,WindowsBase
$BG = '#22242B'; $EDGE = '#4A4F5C'; $WH = '#F3F6F4'
$inv = [Globalization.CultureInfo]::InvariantCulture
function ToColor($h) { [Windows.Media.Color][Windows.Media.ColorConverter]::ConvertFromString($h) }
function Brush($h) { New-Object Windows.Media.SolidColorBrush (ToColor $h) }
function NewPt($x, $y) { New-Object Windows.Point $x, $y }
function NewRect($x, $y, $w, $h) { New-Object Windows.Rect $x, $y, $w, $h }
# pad drawn in a 24-unit box, then scaled and moved into the tile
$padPath = 'M7.2,6.5 H16.8 C19.4,6.5 21,8.4 21.6,11.2 L22.6,16.2 C23,18.3 21.9,19.8 20.4,19.8 C19.2,19.8 18.4,19 17.7,18 L16.6,16.4 H7.4 L6.3,18 C5.6,19 4.8,19.8 3.6,19.8 C2.1,19.8 1,18.3 1.4,16.2 L2.4,11.2 C3,8.4 4.6,6.5 7.2,6.5 Z'
$script:S = 1; $script:OX = 0; $script:OY = 0
function UnitX($u) { $script:OX + $u*$script:S }
function UnitY($v) { $script:OY + $v*$script:S }
function UnitRect($x, $y, $w, $h) { NewRect (UnitX $x) (UnitY $y) ($w*$script:S) ($h*$script:S) }
function DrawDigit($c, $txt, $cx, $cy, $h, $col) {
  $ft = New-Object Windows.Media.FormattedText $txt, $inv, 'LeftToRight', (New-Object Windows.Media.Typeface (New-Object Windows.Media.FontFamily 'Bahnschrift'), 'Normal', 'Bold', 'Normal'), 100, (Brush $col), 1.0
  $g = $ft.BuildGeometry((NewPt 0 0)); $b = $g.Bounds; $k = $h / $b.Height
  $t = New-Object Windows.Media.TransformGroup
  $t.Children.Add((New-Object Windows.Media.TranslateTransform (-$b.X - $b.Width/2), (-$b.Y - $b.Height/2)))
  $t.Children.Add((New-Object Windows.Media.ScaleTransform $k, $k)); $t.Children.Add((New-Object Windows.Media.TranslateTransform $cx, $cy)); $g.Transform = $t
  $c.DrawGeometry((Brush $col), $null, $g)
}
function Lines($c, $n) {
  $tile = New-Object Windows.Media.RectangleGeometry (NewRect 0 0 $n $n), ($n*0.22), ($n*0.22)
  $c.PushClip($tile)
  $cx = $n/2; $cy = $n/2 + $n*0.02
  $col = Brush '#767E92'
  if ($true) {
    $cnt = if ($n -lt 32) { 12 } else { 28 }
    $rnd = New-Object Random 7
    for ($i = 0; $i -lt $cnt; $i++) {
      $a = ($i + 0.5*$rnd.NextDouble()) * 2*[Math]::PI / $cnt
      $rin = $n*(0.30 + 0.10*$rnd.NextDouble()); if ($n -lt 32) { $rin = $n*0.40 }
      $w = $n*(0.022 + 0.022*$rnd.NextDouble()); if ($n -lt 32) { $w = [Math]::Max(1.2, $n*0.05) }
      $rout = $n*0.9
      $ux = [Math]::Cos($a); $uy = [Math]::Sin($a); $px = -$uy; $py = $ux
      $f = New-Object Windows.Media.StreamGeometry; $k = $f.Open()
      $k.BeginFigure((NewPt ($cx+$ux*$rin) ($cy+$uy*$rin)), $true, $true)
      $k.LineTo((NewPt ($cx+$ux*$rout+$px*$w) ($cy+$uy*$rout+$py*$w)), $true, $false)
      $k.LineTo((NewPt ($cx+$ux*$rout-$px*$w) ($cy+$uy*$rout-$py*$w)), $true, $false)
      $k.Close(); $c.DrawGeometry($col, $null, $f)
    }
  }
  $c.Pop()
}
function RR($x,$y,$w,$h,$r) { New-Object Windows.Media.RectangleGeometry (NewRect $x $y $w $h), $r, $r }
function El($cx,$cy,$rx,$ry) { New-Object Windows.Media.EllipseGeometry (NewPt $cx $cy), $rx, $ry }
function Blue($g) { New-Object Windows.Media.LinearGradientBrush (ToColor '#A6D6E3'), (ToColor '#3F7EA8'), 90.0 }
function DPad($c,$cx,$cy,$s) { $k=$s/3; $c.DrawRoundedRectangle((Brush $BG),$null,(NewRect ($cx-$s/2) ($cy-$k/2) $s $k),($k*0.2),($k*0.2)); $c.DrawRoundedRectangle((Brush $BG),$null,(NewRect ($cx-$k/2) ($cy-$s/2) $k $s),($k*0.2),($k*0.2)) }
function Body($c,$n,$parts) {
  $halo = New-Object Windows.Media.Pen (Brush $BG), ($n*0.06)
  foreach ($g in $parts) { $c.DrawGeometry((Brush $BG), $halo, $g) }
  foreach ($g in $parts) { $c.DrawGeometry((Brush $WH), $null, $g) }
}
# four face buttons in a diamond, as slightly rounded squares: o = step from the centre, d = key size, rr = corner radius, so = shadow offset (0 = none)
function FaceKeys($c, $cx, $cy, $o, $d, $rr, $so, $shine) {
  $dirs = @(@(0,-1),@(1,0),@(0,1),@(-1,0))
  if ($so -gt 0) { $sb = Brush '#2A5A7E'; foreach ($q in $dirs) { $c.DrawRoundedRectangle($sb,$null,(NewRect ($cx+$q[0]*$o-$d/2+$so) ($cy+$q[1]*$o-$d/2+$so) $d $d),$rr,$rr) } }
  $pb = Brush $BG
  foreach ($q in $dirs) {
    $px = $cx+$q[0]*$o-$d/2; $py = $cy+$q[1]*$o-$d/2
    $c.DrawRoundedRectangle($pb,$null,(NewRect $px $py $d $d),$rr,$rr)
    if ($shine) { $c.DrawRoundedRectangle((Brush '#4A5062'),$null,(NewRect ($px+$d*0.18) ($py+$d*0.16) ($d*0.34) ($d*0.16)),($d*0.08),($d*0.08)) }
  }
}
# the handheld fills the whole icon (no tile behind it); a dark outline keeps it visible on light and dark taskbars
# white controller, blue screen inside a white border, + and - in the screen, two antennas on top
# 48 px and below: placed on whole pixels so it stays sharp
# controller outline inside the box x,y,w,h: flat top, sides that widen down into two round grips, an arch between them
function Pad($x, $y, $w, $h) {
  $q = @(0.20,0, 0.80,0, 0.90,0, 0.935,0.07, 0.95,0.18, 1.0,0.74, 1.02,0.92, 0.97,1.0, 0.895,1.0, 0.82,1.0, 0.79,0.93, 0.745,0.845, 0.72,0.80, 0.70,0.785, 0.66,0.785)
  $p = @(); for ($i = 0; $i -lt $q.Count; $i += 2) { $p += ,@($q[$i], $q[$i+1]) }
  $R = { param($a) NewPt ($x+[Math]::Min(1.0,$a[0])*$w) ($y+$a[1]*$h) }; $M = { param($a) NewPt ($x+(1-[Math]::Min(1.0,$a[0]))*$w) ($y+$a[1]*$h) }
  $f = New-Object Windows.Media.StreamGeometry; $k = $f.Open()
  $k.BeginFigure((& $R $p[0]), $true, $true); $k.LineTo((& $R $p[1]), $true, $true)
  $k.BezierTo((& $R $p[2]), (& $R $p[3]), (& $R $p[4]), $true, $true); $k.LineTo((& $R $p[5]), $true, $true)
  $k.BezierTo((& $R $p[6]), (& $R $p[7]), (& $R $p[8]), $true, $true); $k.BezierTo((& $R $p[9]), (& $R $p[10]), (& $R $p[11]), $true, $true)
  $k.BezierTo((& $R $p[12]), (& $R $p[13]), (& $R $p[14]), $true, $true); $k.LineTo((& $M $p[14]), $true, $true)
  $k.BezierTo((& $M $p[13]), (& $M $p[12]), (& $M $p[11]), $true, $true); $k.BezierTo((& $M $p[10]), (& $M $p[9]), (& $M $p[8]), $true, $true)
  $k.BezierTo((& $M $p[7]), (& $M $p[6]), (& $M $p[5]), $true, $true); $k.LineTo((& $M $p[4]), $true, $true)
  $k.BezierTo((& $M $p[3]), (& $M $p[2]), (& $M $p[1]), $true, $true)
  $k.Close(); $f
}
function Handheld($c, $n) {
  $snap = $n -le 48
  $pen = if ($snap) { 2 } else { $n*0.05 }; $hw = $pen/2
  $x = $hw; $w = $n - $pen
  # two antennas tilted out in a V (like an old TV), one on each side of the top; the body moves down to make room for them
  $ta = if ($snap) { [Math]::Max(4, [Math]::Round($n*0.15)) } else { $n*0.15 }
  $y = $hw + $ta
  $h = $n - $hw - $y
  $halo = New-Object Windows.Media.Pen (Brush $BG), $pen
  $aw = if ($snap) { [Math]::Max(1, [Math]::Round($n*0.05)) } else { $n*0.045 }
  $ar = if ($snap) { [Math]::Max(1, $n*0.05) } else { $n*0.05 }
  $ants = @()
  foreach ($sd in @(-1, 1)) {
    $bx = $n/2 + $sd*$n*0.12; $tx = $n/2 + $sd*$n*0.30
    if ($snap) { $bx = [Math]::Floor($bx)+0.5; $tx = [Math]::Floor($tx)+0.5 }
    $ty = $hw + $ar
    $ants += ,@($bx, ($y + $n*0.05), $tx, $ty)
  }
  # outline pass for the antennas, then their white fill; the body is drawn over their feet
  foreach ($a in $ants) {
    $op = New-Object Windows.Media.Pen (Brush $BG), ($aw + $pen); $op.StartLineCap='Round'; $op.EndLineCap='Round'
    $c.DrawLine($op, (NewPt $a[0] $a[1]), (NewPt $a[2] $a[3])); $c.DrawEllipse((Brush $BG), $null, (NewPt $a[2] $a[3]), ($ar+$hw), ($ar+$hw))
  }
  foreach ($a in $ants) {
    $fp = New-Object Windows.Media.Pen (Brush $WH), $aw; $fp.StartLineCap='Round'; $fp.EndLineCap='Round'
    $c.DrawLine($fp, (NewPt $a[0] $a[1]), (NewPt $a[2] $a[3])); $c.DrawEllipse((Brush $WH), $null, (NewPt $a[2] $a[3]), $ar, $ar)
  }
  # game controller shape: wide body with a grip on each side, no buttons
  $g = Pad $x $y $w $h
  $c.DrawGeometry((Brush $BG), $halo, $g); $c.DrawGeometry((Brush $WH), $null, $g)
  # the screen in the middle of the controller, with a white border around it
  $mx = $n*0.185; $mt = $n*0.09; $sh = $n*0.45
  if ($snap) { $mx = [Math]::Round($mx); $mt = [Math]::Max(1, [Math]::Round($mt)); $sh = [Math]::Floor($sh - 0.5 + [Math]::Min(0.5, ($n-16)/8)); $sx = $mx; $sw = $n-2*$mx } else { $sx = $mx; $sw = $n-2*$mx }
  $sy = $y+$mt
  if (-not $snap) { $c.DrawRoundedRectangle((Brush $BG),$null,(NewRect ($sx-$n*0.012) ($sy-$n*0.012) ($sw+$n*0.024) ($sh+$n*0.024)),($n*0.04),($n*0.04)) }
  $c.DrawRoundedRectangle((Blue 0),$null,(NewRect $sx $sy $sw $sh),([Math]::Max(0.5,$n*0.03)),([Math]::Max(0.5,$n*0.03)))
  # a plain + at the top left and a plain - at the bottom right of the screen
  $L = [Math]::Min($sw*0.40, $sh*0.58); $t = $L*0.30
  $c1x = $sx+$sw*0.29; $c1y = $sy+$sh*0.33; $c2x = $sx+$sw*0.71; $c2y = $sy+$sh*0.67
  if ($snap) {
    # odd sizes on half-pixel centres stay sharp
    $L = OddR $L; $t = [Math]::Max(1, (OddR $t))
    $c1x = [Math]::Floor($c1x)+0.5; $c1y = [Math]::Floor($c1y)+0.5; $c2x = [Math]::Floor($c2x)+0.5; $c2y = [Math]::Floor($c2y)+0.5
  }
  $rr = if ($t -le 1) { 0 } else { $t*0.2 }
  $pb = Brush $BG
  $c.DrawRoundedRectangle($pb,$null,(NewRect ($c1x-$L/2) ($c1y-$t/2) $L $t),$rr,$rr)
  $c.DrawRoundedRectangle($pb,$null,(NewRect ($c1x-$t/2) ($c1y-$L/2) $t $L),$rr,$rr)
  $c.DrawRoundedRectangle($pb,$null,(NewRect ($c2x-$L/2) ($c2y-$t/2) $L $t),$rr,$rr)
}
# nearest odd whole number (so a shape centred on a pixel stays sharp)
function OddR($v) { $o = [int][Math]::Round($v); if ($o % 2 -eq 0) { if ($v -ge $o) { $o + 1 } else { $o - 1 } } else { $o } }function DrawRaw([int]$n) {
  $v = New-Object Windows.Media.DrawingVisual; $c = $v.RenderOpen()
  $r = [Math]::Round($n * 0.22); $e = [Math]::Max(1, $n / 64)
  Handheld $c $n
  $c.Close()
  $b = New-Object Windows.Media.Imaging.RenderTargetBitmap $n, $n, 96, 96, ([Windows.Media.PixelFormats]::Pbgra32); $b.Render($v)
  $enc = New-Object Windows.Media.Imaging.PngBitmapEncoder; $enc.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($b))
  $m = New-Object IO.MemoryStream; $enc.Save($m); ,$m.ToArray()
}# keep only the png bytes (WPF calls can leak values into the output)
function Draw([int]$n) { $o = @(DrawRaw $n); ,[byte[]]$o[-1] }$sizes = 16,20,24,32,40,48,64,256; $pngs = @(); foreach ($n in $sizes) { $pngs += ,(Draw $n) }
$w = New-Object IO.BinaryWriter ([IO.File]::Create("$Src\app.ico"))
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$sizes.Count); $off = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) { $n = $sizes[$i] % 256; $w.Write([byte]$n); $w.Write([byte]$n); $w.Write([byte]0); $w.Write([byte]0); $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$pngs[$i].Length); $w.Write([uint32]$off); $off += $pngs[$i].Length }
foreach ($p in $pngs) { $w.Write($p) }; $w.Close()
[IO.File]::WriteAllBytes("$Src\art\app-icon.png", (Draw 64))
'icon done'
