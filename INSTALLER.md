# Instalador OpenPOS 2027

## 📦 WiX Toolset MSI Installer

### Requisitos previos
- WiX Toolset v3.x o superior
- Visual Studio Build Tools

### Instalación WiX

#### Opción 1: Chocolatey (recomendado)
```powershell
choco install wixtoolset --no-progress -y
```

#### Opción 2: Descarga directa
```powershell
Invoke-WebRequest -Uri "https://github.com/wixtoolset/wix3/releases/download/wix311rtm/wix311.exe" -OutFile "wix311.exe"
Start-Process "wix311.exe" -ArgumentList "/quiet"
```

### Compilación del MSI

#### Desde PowerShell
```powershell
cd OpenPOS\Installers
.\Compile-Msi.ps1 -Configuration Release
```

#### Manualmente con WiX
```cmd
# 1. Compilar con candle (preprocessor)
candle.exe OpenPOS.wxs -out OpenPOS.wixobj

# 2. Vincular con light (linker)
light.exe OpenPOS.wixobj -out OpenPOS-Setup.msi
```

### Archivo OpenPOS.wxs

```xml
<Product Id="*" Name="OpenPOS 2026" Version="2026.1.0" ...>
  <Package InstallerVersion="200" Compressed="yes" />
  
  <Directory Id="TARGETDIR" Name="SourceDir">
    <Directory Id="ProgramFilesFolder">
      <Directory Id="INSTALLFOLDER" Name="OpenPOS">
        <!-- Main application -->
        <Component Id="MainApplication" Guid="*">
          <File Id="OpenPOS.exe" Name="openPOS.exe" 
                Source="bin\$(var.Configuration)\openPOS.exe" KeyPath="yes" />
        </Component>
        
        <!-- Configuration -->
        <Component Id="AppConfig" Guid="*">
          <File Id="app.config" Name="app.config" 
                Source="app.config" KeyPath="yes" />
        </Component>
        
        <!-- License -->
        <Component Id="License" Guid="*">
          <File Id="LICENSE" Name="LICENSE" 
                Source="LICENSE" KeyPath="yes" />
        </Component>
      </Directory>
    </Directory>
  </Directory>
</Product>
```

### Componentes incluidos

| Componente | Descripción | Archivos |
|------------|-------------|----------|
| MainApplication | Aplicación principal | openPOS.exe |
| AppConfig | Configuración WCF | app.config |
| License | Licencia MIT | LICENSE |
| Readme | Documentación | README.md |
| AppIcon | Ícono de aplicación | openPOS.ico |
| DataDirectory | Carpeta de datos | (creada) |
| DesktopShortcut | Acceso rápido | - |
| ProgramMenuShortcut | Menú Inicio | - |

### Propiedades del instalador

- **Nombre**: OpenPOS 2026
- **Versión**: 2026.1.0
- **Fabricante**: OpenPOS Community
- **Idioma**: 1033 (Inglés - USA)
- **Arquitectura**: x64
- **Alcance**: perMachine
- **UAC**: Solicitado solo para instalador SQL Server Express

### Personalización

#### Cambiar versión
```xml
<Product Version="2027.1.0" ...>
```

#### Cambiar nombre de instalación
```xml
<Directory Id="INSTALLFOLDER" Name="OpenPOS-Franchise">
```

#### Agregar componentes adicionales
```xml
<Component Id="CustomComponent" Guid="*">
  <File Id="CustomFile" Name="custom.dll" 
        Source="bin\Release\custom.dll" KeyPath="yes" />
</Component>
<Feature Id="Complete" Level="1">
  <ComponentRef Id="CustomComponent" />
</Feature>
```

### Depuración del instalador

```cmd
# Habilitar logging
msiexec /i OpenPOS-Setup.msi /l*v install.log

# Ver logs detallados
type install.log | more
```

### Desinstalación

```cmd
msiexec /x OpenPOS-Setup.msi
```

### Errores comunes

| Error | Causa | Solución |
|-------|-------|----------|
| WiX no encontrado | WiX no instalado | Instalar WiX Toolset |
| c1010: MSBuild no encontrado | VS BuildTools faltantes | Instalar Visual Studio Build Tools |
| Package version conflict | Versión existente | Usar /quiet o cambiar versión |

### Build automático

El CI/CD está configurado para compilar el MSI si WiX está disponible:

```yaml
# .github/workflows/build.yml
- name: Install WiX Toolset
  if: env.WIX_AVAILABLE == 'true'
  run: choco install wixtoolset --no-progress

- name: Build MSI Installer
  if: env.WIX_AVAILABLE == 'true'
  run: |
    cd OpenPOS/Installers
    powershell -File Compile-Msi.ps1 -Configuration Release
```

---

## 🎯 Resumen del Instalador

- **Formato**: MSI (Windows Installer)
- **Compatibilidad**: Windows 10/11 x64
- **Requisitos**: .NET Framework 4.8
- **Modo**: Instalación empresarial (perMachine)
- **UAC**: Solicitado solo para SQL Server Express

**OpenPOS 2027 - Instalador Profesional**