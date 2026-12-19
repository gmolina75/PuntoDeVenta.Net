# Script para análisis con SonarQube
# Requiere: SonarQube Server o SonarQube Cloud

param(
    [string]$SonarServerUrl = "http://localhost:9000",
    [string]$SonarToken = "your-token-here",
    [string]$ProjectName = "OpenPOS"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "SonarQube Analysis for OpenPOS" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Requisitos previos:" -ForegroundColor Yellow
Write-Host "1. SonarQube Server accesible en $SonarServerUrl" -ForegroundColor White
Write-Host "2. Token de análisis válido" -ForegroundColor White
Write-Host "3. MSBuild para .NET Framework" -ForegroundColor White
Write-Host ""

Write-Host "Para usar SonarQube con .NET Framework 4.8:" -ForegroundColor Yellow
Write-Host "1. Usar SonarQube Scanner CLI" -ForegroundColor White
Write-Host "2. Ejecutar análisis con MSBuild" -ForegroundColor White
Write-Host ""

Write-Host "Comandos sugeridos:" -ForegroundColor Green
Write-Host "@`' sonar-scanner`'" -ForegroundColor Gray
Write-Host "  -D`"_sonar.projectKey=$ProjectName`"" -ForegroundColor Gray
Write-Host "  -D`"_sonar.host.url=$SonarServerUrl`"" -ForegroundColor Gray
Write-Host "  -D`"_sonar.login=$SonarToken`"" -ForegroundColor Gray
Write-Host "  -D`"_sonar.sources=OpenPOS`"" -ForegroundColor Gray
Write-Host "  -D`"_sonar.exclusions=**/bin/**,**/obj/**,**/*.Designer.cs,**/*.resources**"" -ForegroundColor Gray
Write-Host ""

Write-Host "Integraciones recomendadas:" -ForegroundColor Yellow
Write-Host "- Quality Gates para fail builds" -ForegroundColor White
Write "- Pull Request Decoration" -ForegroundColor White
Write-Host "- Branch Analysis" -ForegroundColor White
Write-Host "- Coverage Thresholds (80% min)" -ForegroundColor White
Write-Host ""

Write-Host "Métricas a monitorear:" -ForegroundColor Yellow
Write-Host "1. Bugs y Vulnerabilidades (>0)" -ForegroundColor White
Write-Host "2. Code Smells (<500 recomendado)" -ForegroundColor White
Write-Host "3. Cognitive Complexity (<15 por método)" -ForegroundColor White
Write-Host "4. Duplicated Lines (<3%)" -ForegroundColor White
Write-Host "5. Coverage (>80%)" -ForegroundColor White
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "✅ Script completado" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan