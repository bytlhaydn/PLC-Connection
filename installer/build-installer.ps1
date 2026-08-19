# POLAR kurulum paketini (Setup.exe) sifirdan uretir.
#
# Adimlar:
#   1) Onceki publish ciktisini temizler (eski/dolu bir veritabani veya test
#      verisi yanlislikla pakete girmesin diye - publish her zaman "temiz"
#      bir cikti klasorune yazilir, ama emin olmak icin baztan siliyoruz).
#   2) Ana projeyi self-contained (kendi .NET calisma zamanini icerir, hedef
#      makinede ayrica .NET kurulmasi gerekmez) win-x64 Release olarak
#      publish eder. Plc_connection.vbproj'daki CopyTiaOpennessHostToPublishDir
#      hedefi TiaOpennessHost.exe'yi otomatik olarak publish ciktisina kopyalar.
#   3) Inno Setup derleyicisini (ISCC.exe) bulur ve Setup.iss'i derler.
#
# Onkosul: Inno Setup 6 kurulu olmali (https://jrsoftware.org/isdl.php,
# ucretsiz). Kurulu degilse script bunu soyler ve durur.
#
# -Version: verilirse Setup.iss'in kendi varsayilan "1.0.0" yerine bu
# surumu kullanir (ISCC'nin /D komut satiri gecisiyle) - release.yml
# bunu pushlanan git tag'inden (orn. v1.2.3 -> 1.2.3) turetip gecirir,
# boylece Setup.iss'i her surumde elle guncellemeye gerek kalmaz.
param(
    [string]$Version
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$vbproj = Join-Path $repoRoot "WinFormsApp1\Plc_connection.vbproj"
$publishDir = Join-Path $repoRoot "publish\win-x64"
$issFile = Join-Path $PSScriptRoot "Setup.iss"

Write-Host "==> Onceki publish ciktisi temizleniyor: $publishDir"
if (Test-Path $publishDir) {
    Remove-Item -Recurse -Force $publishDir
}

Write-Host "==> dotnet publish (self-contained, win-x64, Release) calistiriliyor..."
dotnet publish $vbproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o $publishDir
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish basarisiz oldu (exit code $LASTEXITCODE)."
}

$dbLeftover = Get-ChildItem -Path $publishDir -Filter "*.db" -Recurse -ErrorAction SilentlyContinue
if ($dbLeftover) {
    throw "Publish ciktisinda beklenmeyen bir .db dosyasi bulundu: $($dbLeftover.FullName). Kuruluma dolu bir veritabani sizmasin diye durduruldu."
}

$tiaHostExe = Join-Path $publishDir "TiaOpennessHost\TiaOpennessHost.exe"
if (-not (Test-Path $tiaHostExe)) {
    Write-Warning "TiaOpennessHost.exe publish ciktisinda bulunamadi ($tiaHostExe). TIA Openness entegrasyonu kurulan pakette calismayabilir."
}

Write-Host "==> Inno Setup derleyicisi (ISCC.exe) araniyor..."
$isccCandidates = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$Env:ProgramFiles\Inno Setup 6\ISCC.exe",
    "$Env:LocalAppData\Programs\Inno Setup 6\ISCC.exe"
)
$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    $onPath = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($onPath) { $iscc = $onPath.Source }
}

if (-not $iscc) {
    Write-Host ""
    Write-Host "Inno Setup bulunamadi. Kurulum paketini derlemek icin once Inno Setup 6'yi kurun:"
    Write-Host "  https://jrsoftware.org/isdl.php"
    Write-Host ""
    Write-Host "Kurduktan sonra bu scripti tekrar calistirin, ya da manuel olarak:"
    Write-Host "  ISCC.exe `"$issFile`""
    throw "Inno Setup (ISCC.exe) bulunamadi."
}

Write-Host "==> Setup.iss derleniyor ($iscc)..."
if ($Version) {
    Write-Host "    Surum override: $Version"
    & $iscc "/DMyAppVersion=$Version" $issFile
} else {
    & $iscc $issFile
}
if ($LASTEXITCODE -ne 0) {
    throw "ISCC derlemesi basarisiz oldu (exit code $LASTEXITCODE)."
}

Write-Host ""
Write-Host "==> Tamamlandi. Kurulum dosyasi: installer\Output\ klasorunde." -ForegroundColor Green
