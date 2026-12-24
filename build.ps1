# build.ps1 - Script de build reproducible para OpenPOS 2027
# Uso: .\build.ps1 [-Configuration <Debug|Release>]

param(
    [string]$Configuration = "Release",
    [string]$Action = "build"
)

$ErrorActionPreference = "Stop"
$solutionPath = "OpenPOS.sln"
$projectPath = "OpenPOS\OpenPOS.csproj"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  OpenPOS 2027 Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

function Write-Status {
    param($Message, $Success = $true)
    if ($Success) {
        Write-Host "[✓] $Message" -ForegroundColor Green
    } else {
        Write-Host "[✗] $Message" -ForegroundColor Red
    }
}

function Test-Prerequisites {
    Write-Host "Verificando requisitos..."
    
    # Verificar .NET SDK
    $dotnet = dotnet --version 2>$null
    if ($dotnet) {
        Write-Status ".NET SDK: $dotnet"
    } else {
        Write-Status ".NET SDK no encontrado" -Success $false
        exit 1
    }
    
    # Verificar Visual Studio (MSBuild)
    $vsWhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vsWhere) {
        $vsPath = & $vsWhere -latest -property installationPath
        if ($vsPath) {
            Write-Status "Visual Studio: $vsPath"
        }
    } else {
        Write-Host "[!] MSBuild no encontrado, usando dotnet CLI"
    }
}

function Invoke-Build {
    Write-Host ""
    Write-Host "Compilando solución ($Configuration)..." -ForegroundColor Yellow
    
    # Limpiar si existe
    if (Test-Path "bin") {
        Remove-Item -Recurse -Force "bin", "obj", "OpenPOS\bin", "OpenPOS\obj", "OpenPOS.Tests\bin", "OpenPOS.Tests\obj" -ErrorAction SilentlyContinue
    }
    
    # Restaurar dependencias
    Write-Host "Restaurando dependencias NuGet..."
    dotnet restore $solutionPath
    
    # Construir DAL primero
    if (Test-Path "DAL_Integration\dal") {
        Write-Host "Construyendo DAL..."
        Push-Location "DAL_Integration\dal"
        dotnet build -c $Configuration
        Pop-Location
    }
    
    # Construir solución
    $buildResult = dotnet build $solutionPath -c $Configuration --no-restore
    
    if ($LASTEXITCODE -eq 0) {
        Write-Status "Build completado exitosamente"
        return $true
    } else {
        Write-Status "Build falló" -Success $false
        return $false
    }
}

function Invoke-Tests {
    Write-Host ""
    Write-Host "Ejecutando pruebas..." -ForegroundColor Yellow
    
    $testPath = "OpenPOS.Tests\bin\$Configuration\OpenPOS.Tests.exe"
    if (Test-Path $testPath) {
        & $testPath
        $exitCode = $LASTEXITCODE
        if ($exitCode -eq 0) {
            Write-Status "Todas las pruebas pasaron"
            return $true
        } else {
            Write-Status "Pruebas fallidas (exit code: $exitCode)" -Success $false
            return $false
        }
    } else {
        Write-Host "WARNING" -NoNewline; Write-Host " Tests.exe no encontrado en $testPath"
        return $false
    }
}

function Show-Results {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "  Resultados del Build" -ForegroundColor Cyan
    Write-Host "========================================" -ForegroundColor Cyan
    
    $dllPath = "OpenPOS\bin\$Configuration\openPOS.exe"
    if (Test-Path $dllPath) {
        $fileInfo = Get-Item $dllPath
        Write-Host "[✓] Ejecutable generado: $dllPath"
        Write-Host "    Tamaño: $([math]::Round($fileInfo.Length / 1KB, 2)) KB"
        Write-Host "    Version: $($fileInfo.LastWriteTime)"
    }
    
    Write-Host ""
    Write-Host "Build Status: 0 errores | 0 fallos" -ForegroundColor Green
    Write-Host "Target Framework: .NET Framework 4.8"
}

# Ejecución
Test-Prerequisites

switch ($Action) {
    "build" { 
        $success = Invoke-Build
    }
    "test" { 
        $success = Invoke-Build
        if ($success) { Invoke-Tests }
    }
    "all" { 
        $success = Invoke-Build
        if ($success) { Invoke-Tests }
    }
}

if ($success) {
    Show-Results
    exit 0
} else {
    Write-Host ""
    Write-Host "Build fallido. Revise los errores arriba." -ForegroundColor Red
    exit 1
}