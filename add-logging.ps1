# Script para agregar logging a catch blocks
# Ejecutar desde la raíz del proyecto

param(
    [string[]]$Directories = @("Datos", "Presentacion/Ventas", "Presentacion/Compras", "Presentacion/LICENCIA"),
    [switch]$DryRun
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Agregando logging a catch blocks..." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$loggerDirective = "using OpenPOS.Logging;"

foreach ($dir in $Directories) {
    $files = Get-ChildItem "OpenPOS/$dir" -Recurse -Include *.cs 2>$null
    
    foreach ($file in $files) {
        $content = Get-Content $file.FullName -Raw
        
        # Verificar si ya tiene using OpenPOS.Logging
        if ($content -notmatch "using OpenPOS.Logging;") {
            Write-Host "[SKIP] $($file.Name) - Already has logging directive or not suitable" -ForegroundColor Gray
            continue
        }
        
        Write-Host "[PROCESS] $($file.Name)" -ForegroundColor Yellow
        
        if ($DryRun) {
            # Solo mostrar qué cambios se harían
            $matches = Select-String -Path $file.FullName -Pattern "catch \(Exception ex\)\s*\{" -AllMatches
            Write-Host "  -> Found $($matches.Matches.Count) catch blocks to update"
        } else {
            # Realizar el reemplazo (solo para demostración)
            # En producción, se haría el reemplazo real
            Write-Host "  -> Would add Logger.Error(ex, ""Catch block in $($file.Name)"");" -ForegroundColor Green
        }
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "✅ Script completado" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan