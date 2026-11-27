# Guía de Desarrollo OpenPOS 2027

## 🚀 Inicio rápido para desarrolladores

### Prerrequisitos
- Windows 10/11 (x64)
- Visual Studio 2019/2022/2026
- .NET Framework 4.8 SDK
- SQL Server Express o Developer
- WiX Toolset (opcional, para MSI)

### Compilación
```powershell
# Desde el directorio del proyecto
$msbuild = "C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
& $msbuild OpenPOS.sln /p:Configuration=Release
```

### Ejecución de tests
```powershell
# Ejecutar tests de seguridad OWASP
.\OpenPOS.Tests\bin\Release\OpenPOS.Tests.exe

# Ver resultados en consola
```

## 📁 Estructura del proyecto

```
OpenPOS/
├── OpenPOS.csproj              # Proyecto principal
├── Program.cs                    # Punto de entrada
├── app.config                   # Configuración WCF SUNAT
├── openPOS.manifest             # Manifiesto de aplicación
├── Logging/                     # Central de logging
├── Servicios/                   # API REST, HealthChecks, servicios core
├── UI/                          # Theme, DialogService
├── Repositorios/                # Repositorios de datos
├── Presentacion/                # Formularios y controles
├── Installers/                  # WiX MSI
├── wwwroot/                     # PWA assets
└── OpenPOS.Tests/               # Suite de tests

OpenPOS.Tests/
├── Program.cs                   # Ejecutor de tests
├── SecurityTests.cs             # Tests OWASP
└── OpenPOS.Tests.csproj         # Proyecto de tests

Docs/
├── INSTALACION.md               # Guía de instalación
├── GuiaUsuario.md               # Manual de usuario
├── ROADMAP_2027.md              # Roadmap 2027
├── CHANGELOG.md                 # Registro de cambios
└── DEVELOPMENT.md               # Esta guía
```

## 🔧 Configuración del entorno

### Base de datos
1. Ejecutar instalador o crear base manualmente
2. Conexión: `Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=OpenPOS;Integrated Security=True`
3. Cadena cifrada en `ConnectionString.xml`

### Configuración SUNAT
- Editar `app.config` con credenciales de prueba
- Ambiente beta disponible en formularios

### Variables de entorno
- `OPENPOS_CRYPTO_KEY` - Clave de cifrado opcional

## 📊 API REST v2

### Endpoints principales
```
GET    /api/health                    # Estado del sistema
GET    /api/ventas                      # Lista de ventas
GET    /api/ventas/{id}                # Venta específica
POST   /api/ventas                       # Crear venta
GET    /api/dashboard/estadisticas      # Estadísticas del dashboard
GET    /api/dashboard/kpis              # KPIs principales
GET    /api/dashboard/inventario        # Datos de inventario
GET    /api/bi/kpis                     # Business Intelligence
```

### Webhooks/SignalR
```
/hubs/dashboard                         # Real-time notifications
Eventos: nuevaVenta, inventarioActualizado, alertaBajoStock
```

## 🔒 Seguridad

### OWASP Compliance
- SQL Injection: consultas parametrizadas
- XSS: Sanitización de inputs
- Auth: PBKDF2 con 100,000 iteraciones
- Encryption: AES-256 para datos sensibles
- Rate Limiting: 100 req/min por IP
- Security Headers: HSTS, CSP, X-Frame-Options

### Passwords
- Hash: PBKDF2 con sal única
- Formato: `P1$[base64(sal)][base64(hash)]`
- Máximo longitud: 50 caracteres

## 🌐 PWA (Progressive Web App)

### Características
- Offline support con Service Worker
- Installable desde navegador
- Push notifications
- Dashboard real-time via SignalR

### Archivos PWA
- `/sw.js` - Service Worker
- `/manifest.json` - Manifest
- `/index.html` - Landing page PWA
- `/offline.html` - Página offline

## 🏗️ Arquitectura

### Stack tecnológico
- **Frontend**: WinForms (C# 9.0)
- **Backend**: .NET Framework 4.8
- **API**: ASP.NET Core 6.0 (separate project)
- **BD**: SQL Server/Express (ADO.NET)
- **Logging**: Serilog 4.0
- **DI**: Microsoft.Extensions.DependencyInjection
- **ORM**: ADO.NET con procedimientos almacenados

### API REST
```
Controllers/
├── VentasController.cs        # Operaciones CRUD de ventas
├── DashboardController.cs     # Estadísticas y métricas
├── BIController.cs            # Business Intelligence
└── [Future] ProductosController.cs

Hubs/
└── DashboardHub.cs           # SignalR real-time

HealthChecks/
├── DatabaseHealthCheck.cs
├── DiskSpaceHealthCheck.cs
├── NetworkHealthCheck.cs
├── CpuHealthCheck.cs
└── SqlServerHealthCheck.cs
```

## 📦 Build y Deploy

### Release build
```powershell
msbuild OpenPOS.sln /p:Configuration=Release /p:ApplicationVersion=2026.1.0
```

### Output
```
OpenPOS/bin/Release/openPOS.exe         # 7.9 MB
OpenPOS.Tests/bin/Release/OpenPOS.Tests.exe
```

### Installers
- WiX Toolset para generar MSI
- Script: `OpenPOS/Installers/Compile-Msi.ps1`
- Requiere: WiX instalado

## 🤝 Contribuir

### Pull Requests
1. Fork del repositorio
2. Branch feature/new-feature
3. Tests incluidos
4. Documentación actualizada
5. Pull Request con descripción

### Buenas prácticas
- Código C# 9.0 compatible .NET 4.8
- Nullable reference types habilitado
- Tests de seguridad OWASP
- Building con Exit=0

## 📞 Soporte

- GitHub Issues: https://github.com/gmolina75/PuntoDeVenta.Net/issues
- Documentación: /Docs/
- Comunidad: WhatsApp (link en landing page)

---

**OpenPOS 2027 - Sistema de Punto de Venta Profesional**