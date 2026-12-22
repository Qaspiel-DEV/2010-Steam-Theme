$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$repo = Split-Path -Parent $here
$out  = Join-Path $repo 'installer\out'
New-Item $out -ItemType Directory -Force | Out-Null

# theme payload = exactly what is committed
if (Test-Path "$out\theme.zip") { Remove-Item "$out\theme.zip" -Force }
git -C $repo archive --format=zip -o "$out\theme.zip" HEAD -- . ':!installer' ':!docs'
(git -C $repo rev-parse HEAD).Trim() | Set-Content "$out\commit.txt" -Encoding ASCII -NoNewline

# icon (PNG inside an ICO container): black tile with a white ring and piston
Add-Type -AssemblyName System.Drawing
$bmp = New-Object System.Drawing.Bitmap 64,64
$g = [System.Drawing.Graphics]::FromImage($bmp); $g.SmoothingMode='AntiAlias'; $g.Clear([System.Drawing.Color]::Black)
$pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::White),5
$g.DrawEllipse($pen,10,8,44,44); $g.FillEllipse([System.Drawing.Brushes]::White,22,20,20,20); $g.FillEllipse([System.Drawing.Brushes]::White,6,44,14,14); $g.DrawLine($pen,12,52,24,38)
$g.FillEllipse([System.Drawing.Brushes]::Black,29,27,7,7)
$ms = New-Object System.IO.MemoryStream; $bmp.Save($ms,[System.Drawing.Imaging.ImageFormat]::Png); $png = $ms.ToArray()
$fs = [System.IO.File]::Create("$out\icon.ico"); $bw = New-Object System.IO.BinaryWriter $fs
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]1)
$bw.Write([byte]64); $bw.Write([byte]64); $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([uint16]1); $bw.Write([uint16]32); $bw.Write([uint32]$png.Length); $bw.Write([uint32]22)
$bw.Write($png); $bw.Close()

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $csc /nologo /target:winexe /optimize+ /out:"$out\2010-Steam-Theme-Setup.exe" /win32icon:"$out\icon.ico" `
  /resource:"$out\theme.zip,theme.zip" /resource:"$out\commit.txt,commit.txt" `
  /resource:"$here\assets\steam2_2010.ico,asset.steam2_2010.ico" /resource:"$here\assets\steam_tray_2010_padded.ico,asset.steam_tray_2010_padded.ico" `
  /resource:"$here\assets\steam_tray_16_2010.tga,asset.steam_tray_16_2010.tga" /resource:"$here\assets\steam_tray_48_2010.tga,asset.steam_tray_48_2010.tga" `
  /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Web.Extensions.dll `
  "$here\Setup.cs" "$here\Icons.cs"
if ($LASTEXITCODE -ne 0) { throw "compile failed" }
Get-Item "$out\2010-Steam-Theme-Setup.exe" | Select Name,Length



