# Builds GameCounting.exe with the compiler that ships with Windows. Nothing to install.
param([string]$Out = "$PSScriptRoot\GameCounting.exe")
$ErrorActionPreference = 'Stop'
$s = Join-Path $PSScriptRoot 'src'; $a = "$s\assets"; $ui = "$s\ui"; $fw = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
if (-not (Test-Path "$a\app.ico")) { & "$PSScriptRoot\tools\icon.ps1" -Src $a } # the icon: a white skull on the dark colour of the window
# WPF finds fonts only in a resource file with this name
$res = Join-Path $env:TEMP 'GameCounting.g.resources'
$rw = New-Object Resources.ResourceWriter $res
Get-ChildItem "$a\fonts\*.ttf" | ForEach-Object { $rw.AddResource("fonts/$($_.Name.ToLowerInvariant())", (New-Object IO.MemoryStream (,[IO.File]::ReadAllBytes($_.FullName)))) }
Get-ChildItem "$a\art\*.png" | ForEach-Object { $rw.AddResource("art/$($_.Name)", (New-Object IO.MemoryStream (,[IO.File]::ReadAllBytes($_.FullName)))) }
$rw.Close()
# each supported game: packs\<id>\game.json (its logo and icon are not here: the program copies them from Steam)
$games = Get-ChildItem "$PSScriptRoot\packs\*\game.json" | ForEach-Object { "/res:$($_.FullName),games/$($_.Directory.Name).json" }
& "$fw\csc.exe" /nologo /codepage:65001 /optimize /warn:4 /target:winexe /platform:x64 "/out:$Out" `
  "/lib:$fw,$fw\WPF" /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /r:System.Xaml.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll `
  "/win32icon:$a\app.ico" "/win32manifest:$a\app.manifest" "/res:$a\app.ico,app.ico" "/res:$ui\Main.xaml,Main.xaml" "/res:$ui\Banner.xaml,Banner.xaml" "/res:$ui\Notice.xaml,Notice.xaml" "/res:$ui\Art.xaml,Art.xaml" "/res:$ui\Scenes.xaml,Scenes.xaml" "/res:$s\web\overlay.html,overlay.html" "/res:$res,GameCounting.g.resources" @games "$s\App.cs" "$s\AutoCount.cs" "$s\Library.cs" "$s\GameArt.cs" "$s\Heads.cs" "$s\Scene.cs"
Remove-Item $res
if ($LASTEXITCODE) { throw 'build failed' }
'built'
