# InstallOpenPOS.ps1 - Script de instalación automatizada
param(
    [string]$InstallPath = "$env:ProgramFiles\OpenPOS",
    [string]$DataPath = "$env:LOCALAPPDATA\OpenPOS\Data",
    [switch]$Silent = $false,
    [switch]$uninstall = $false
)

function Install-OpenPOS {
    Write-Host "🚀 Iniciando instalación de OpenPOS 2026...";

    # Crear directorios
    Write-Host "📁 Creando directorios...";
    if (!(Test-Path $InstallPath)) {
        New-Item -ItemType Directory -Path $InstallPath -Force | Out-Null;
    }
    if (!(Test-Path $DataPath)) {
        New-Item -ItemType Directory -Path $DataPath -Force | Out-Null;
    }

    # Copiar archivos
    Write-Host "📋 Copiando archivos...";
    $sourcePath = Split-Path $PSScriptRoot -Parent;
    $exePath = Join-Path $sourcePath "bin\Release\openPOS.exe";

    if (Test-Path $exePath) {
        Copy-Item $exePath -Destination $InstallPath -Force;
        Write-Host "✅ Archivo principal instalado";
    }

    # Copiar configuración
    $configSource = Join-Path $sourcePath "app.config";
    $configDest = Join-Path $InstallPath "app.config";
    if (Test-Path $configSource) {
        Copy-Item $configSource -Destination $configDest -Force;
    }

    # Crear acceso directo
    $shortcutPath = [Environment]::GetFolderPath("Desktop") + "\OpenPOS 2026.lnk";
    Write-Host "⏺️ Creando acceso directo...";

    # Crear entrada en el menú Inicio
    $startMenuPath = [Environment]::GetFolderPath("CommonStartMenu") + "\Programs\OpenPOS";
    if (!(Test-Path $startMenuPath)) {
        New-Item -ItemType Directory -Path $startMenuPath -Force | Out-Null;
    }

    Write-Host "✅ Instalación completada en: $InstallPath";
    Write-Host "💾 Base de datos en: $DataPath";
}

function Uninstall-OpenPOS {
    Write-Host "🗑️ Desinstalando OpenPOS 2026...";
    
    if (Test-Path $InstallPath) {
        Remove-Item -Path $InstallPath -Recurse -Force;
        Write-Host "✅ Archivos eliminados";
    }
    
    if (Test-Path $DataPath) {
        Remove-Item -Path $DataPath -Recurse -Force;
        Write-Host "✅ Base de datos eliminada";
    }
    
    Write-Host "✅ Desinstalación completada";
}

# Ejecutar
if ($uninstall) {
    Uninstall-OpenPOS;
} else {
    Install-OpenPOS;
}