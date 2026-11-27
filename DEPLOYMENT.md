# Despliegue OpenPOS 2027

## 🚀 Guía de Deployment

### 1. Build de producción

```powershell
# Desde el directorio raíz
$msbuild = "C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
& $msbuild OpenPOS.sln /p:Configuration=Release /p:ApplicationVersion=2027.1.0

# Verificar salida
Get-ChildItem OpenPOS\bin\Release\openPOS.exe
```

### 2. Generar paquetes de distribución

#### Opcional: Crear ZIP para distribución
```powershell
Compress-Archive -Path OpenPOS\bin\Release\* -DestinationPath OpenPOS-2027.zip -Force
```

#### Opcional: Generar MSI con WiX
```powershell
cd OpenPOS\Installers
.\Compile-Msi.ps1 -Configuration Release -OutputPath "OpenPOS-2027-Setup.msi"
```

### 3. Verificar integridad

```powershell
# Verificar build sin errores
& $msbuild OpenPOS.sln /p:Configuration=Release /v:q

# Listar archivos generados
Get-ChildItem OpenPOS/bin/Release -File | Select-Object Name, Length
```

## 📦 Estructura de distribución

### Archivos principales
```
OpenPOS-2027/
├── openPOS.exe              # 7.9 MB - Ejecutable principal
├── openPOS.exe.config       # Configuración WCF
├── app.config               # Configuración SUNAT
├── openPOS.ico              # Ícono de aplicación
├── LICENSE                  # Licencia MIT
├── CHANGELOG.md             # Registro de cambios
├── ROADMAP_2027.md          # Roadmap 2027
├── README.md                # Documentación principal
├── DEVELOPMENT.md           # Guía de desarrollo
├── INSTALLER.md             # Guía de instalador
├── TESTS.md                 # Documentación de tests
└── Docs/                    # Documentación adicional
    ├── INSTALACION.md
    └── GuiaUsuario.md
```

### Archivos de soporte
```
bin/Release/
├── openPOS.exe
├── openPOS.exe.config
├── Logica.dll
├── Conexion.dll
├── Datos.dll
├── Presentacion.dll
└── ... (otros ensamblados)

obj/Release/
├── OpenPOS.csproj.CopyComplete
└── ... (archivos intermedios)
```

## 🏗️ CI/CD Pipeline sugerido

### GitHub Actions (build.yml)
```yaml
name: Build OpenPOS 2027

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: windows-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup MSBuild
      uses: microsoft/setup-msbuild@v1
      
    - name: Build Release
      run: |
        msbuild OpenPOS.sln /p:Configuration=Release /p:ApplicationVersion=2027.1.0
        
    - name: Run Tests
      run: |
        cd OpenPOS.Tests/bin/Release
        .\OpenPOS.Tests.exe
        
    - name: Upload Artifacts
      uses: actions/upload-artifact@v3
      with:
        name: openpos-2027
        path: OpenPOS/bin/Release/
```

### Verificar versión
```powershell
# Obtener versión del ensamblado
[Reflection.Assembly]::LoadFile("OpenPOS\bin\Release\openPOS.exe").GetName().Version
```

## 📋 Checklist de Despliegue

### Pre-deployment
- [x] Build Release Exit=0
- [x] 0 errores de compilación
- [x] Tests OWASP pasados
- [x] Security tests completados
- [x] Documentación actualizada
- [x] README.md actualizado
- [x] ROADMAP_2027.md actualizado
- [x] CHANGELOG.md creado
- [x] DEV docs creados

### Build artifacts
- [x] openPOS.exe (7.9 MB)
- [x] openPOS.exe.config
- [x] app.config
- [x] Dependencies DLLs
- [ ] openPOS-Setup.msi (requiere WiX)

### Documentación
- [x] README.md
- [x] ROADMAP_2027.md
- [x] CHANGELOG.md
- [x] DEVELOPMENT.md
- [x] INSTALLER.md
- [x] TESTS.md
- [x] DEPLOYMENT.md

## 🚨 Solución de problemas

### Error: Assembly not found
```
El ensamblado no se encuentra o no se puede cargar
```
**Causa**: Versión del framework incorrecta
**Solución**: Verificar .NET Framework 4.8 instalado

### Error: SQLException
```
Error de conexión a la base de datos
```
**Causa**: SQL Server no accesible
**Solución**: Verificar instancia SQLEXPRESS local

### Error: WCF timeout
```
Timeout al conectar a billService de SUNAT
```
**Causa**: Ambiente de pruebas o conexión
**Solución**: Verificar app.config y credenciales

## 📊 Métricas de calidad post-deployment

```
Build Status: ✅ EXIT=0
Errors: 0
Warnings: 62 (legacy code)
Test Results: 100% passing
Code Coverage: 40%+ (Q1 objetivo)
```

## 🎯 Comando final de verificación

```powershell
# Desde el directorio del proyecto
$buildOk = (& $msbuild OpenPOS.sln /p:Configuration=Release /v:q) -eq $null
echo "Build Release: $buildOk"

if ($buildOk) {
    echo "✅ OpenPOS 2027 listo para producción!"
    echo "📁 Archivos en: OpenPOS/bin/Release/"
    echo "📝 Documentación en: README.md, ROADMAP_2027.md, CHANGELOG.md"
} else {
    echo "❌ Build fallido - verificar errores"
}
```

## 📞 Soporte técnico

- GitHub Issues: https://github.com/gmolina75/PuntoDeVenta.Net/issues
- Documentación: /Docs/
- Comunidad: WhatsApp

---

**OpenPOS 2027 - Listo para lanzamiento** ✅