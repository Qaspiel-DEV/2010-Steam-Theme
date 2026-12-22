# 2010 Steam Theme - one-line installer. Downloads the setup from the latest release and starts it.
# Usage (PowerShell):  irm https://raw.githubusercontent.com/Qaspiel-DEV/2010-Steam-Theme/main/installer/install.ps1 | iex
$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$exe = Join-Path $env:TEMP '2010-Steam-Theme-Setup.exe'
Invoke-WebRequest 'https://github.com/Qaspiel-DEV/2010-Steam-Theme/releases/latest/download/2010-Steam-Theme-Setup.exe' -OutFile $exe -UseBasicParsing
Start-Process $exe -Wait
Remove-Item $exe -Force -ErrorAction SilentlyContinue
