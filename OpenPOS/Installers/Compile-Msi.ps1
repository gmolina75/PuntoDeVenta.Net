# Compile-Msi.ps1 - Script para compilar el instalador MSI
# Uso: .\Compile-Msi.ps1 [-Configuration <Debug|Release>]

param(
    [string]$Configuration = "Release",
    [string]$OutputPath = ".\bin\Release\OpenPOS-Setup.msi"
)

# Verificar si WiX está instalado
$wixPath = "${env:ProgramFiles(x86)}\WiX Toolset\*"
$wixTools = Get-ChildItem $wixPath -ErrorAction SilentlyContinue

if (-not $wixTools) {
    Write-Host "⚠ WiX Toolset no encontrado. Instalación requerida." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Descargue WiX desde: https://wixtoolset.org/releases/"
    Write-Host "O instale con: choco install wixtoolset --no-progress"
    Write-Host ""
    Write-Host "El archivo .wxs está listo en: OpenPOS/Installers/OpenPOS.wxs"
    Write-Host "Compilación manual cuando WiX esté instalado:"
    Write-Host "  candle.exe OpenPOS.wxs"
    Write-Host "  light.exe OpenPOS.wixobj"
    exit 0
}

Write-Host "🔧 Compilando instalador MSI de OpenPOS 2026..." -ForegroundColor Cyan

# Ruta del archivo fuente
$scriptDir = Split-Path $MyInvocation.MyCommand.Path
$wxsPath = Join-Path $scriptDir "OpenPOS.wxs"
$candlePath = Get-ChildItem $wixPath -Filter "candle.exe" -ErrorAction SilentlyContinue | Select-Object -First 1
$lightPath = Get-ChildItem $wixPath -Filter "light.exe" -ErrorAction SilentlyContinue | Select-Object -First 1

if (-not (Test-Path $wxsPath)) {
    Write-Host "❌ Error: OpenPOS.wxs no encontrado" -ForegroundColor Red
    exit 1
}

# Compilar con candle (preprocessor)
Write-Host "  Compilando con candle..." -ForegroundColor Gray
& candle.exe -nologo -out "$scriptDir\OpenPOS.wixobj" -dConfiguration=$Configuration "$wxsPath"

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Error en candle.exe" -ForegroundColor Red
    exit 1
}

# Compilar con light (linker)
Write-Host "  Compilando con light..." -ForegroundColor Gray
& light.exe -nologo -out $OutputPath "$scriptDir\OpenPOS.wixobj"

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Error en light.exe" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "✅ Instalador MSI creado: $OutputPath" -ForegroundColor Green
Write-Host "   Tamaño: $((Get-Item $OutputPath).Length / 1MB).F2 MB" -ForegroundColor Gray

# Limpiar archivos intermedios
Remove-Item "$scriptDir\OpenPOS.wixobj" -Force -ErrorAction SilentlyContinue

Write-Host ""
Write-Host "📦 Listo. El instalador está en: $OutputPath" -ForegroundColor Cyan