# Uygulamayı derleyip teslim\HastaneOtomasyonu-Setup.exe dosyasını üretir.
# Gerekenler: .NET SDK ve Inno Setup 6 (https://jrsoftware.org/isdl.php)
# Kullanım: powershell -ExecutionPolicy Bypass -File kurulum\setup-olustur.ps1

$ErrorActionPreference = 'Stop'
$kok = Split-Path $PSScriptRoot
$yayin = Join-Path $kok 'artifacts\yayin'

$derleyici = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $derleyici) { throw 'Inno Setup 6 bulunamadı. https://jrsoftware.org/isdl.php adresinden kurunuz.' }

# Eski yayından kalan dosyalar setup'a girmesin
if (Test-Path $yayin) { Remove-Item $yayin -Recurse -Force }

dotnet publish (Join-Path $kok 'HospitalAutomation.UI') -c Release -r win-x64 --self-contained false `
    -p:SatelliteResourceLanguages=tr -o $yayin -nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw 'Yayınlama başarısız oldu.' }

& $derleyici /Qp (Join-Path $PSScriptRoot 'HastaneOtomasyonu.iss')
if ($LASTEXITCODE -ne 0) { throw 'Setup dosyası oluşturulamadı.' }

Get-Item (Join-Path $kok 'teslim\HastaneOtomasyonu-Setup.exe') | Select-Object FullName, Length
