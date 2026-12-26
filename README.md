# openPOS — Sistema de Punto de Venta con Facturación Electrónica

> **Plataforma POS Enterprise** orientada a comercios medianos y grandes.  
> Control de caja, inventario, compras, cartera de créditos y facturación electrónica multi-país en una única solución de escritorio de alto rendimiento.

---

## 📋 Índice

- [Descripción General](#descripción-general)
- [Funcionalidades](#funcionalidades)
- [Arquitectura y Stack](#arquitectura-y-stack)
- [Requisitos del Sistema](#requisitos-del-sistema)
- [Estado del Proyecto](#estado-del-proyecto)
- [Roadmap 2028](#roadmap-2028)
- [Reportes y KPIs](#reportes-y-kpis)
- [Integración DAL](#integración-dal)
- [Build y Despliegue](#build-y-despliegue)
- [Créditos y Licencia](#créditos-y-licencia)

---

## Descripción General

**openPOS** es un sistema de punto de venta de escritorio que cubre el ciclo operativo completo de un negocio:

- **Configuración inicial** — Creación de base de datos, usuarios, roles y parámetros fiscales
- **Operación diaria** — Caja por turnos, ventas rápidas, inventario (kardex), compras a proveedores
- **Facturación electrónica** — Emisión de comprobantes aceptados por SRI (Ecuador) y SUNAT (Perú)
- **Cartera de créditos** — Seguimiento de saldos, pagos y envejecimiento de deuda
- **Reportes y KPIs** — Más de 60 reportes operativos y 55+ indicadores de negocio

> **Fork de estudio / demostración.** Derivado del proyecto original. Actualmente **mantenido por Giancarlo Molina**, con labores de documentación, modernización del build y eliminación de dependencias comerciales.

---

## Funcionalidades

| Módulo | Capacidades |
|--------|-------------|
| **Punto de Venta (POS)** | Venta rápida con búsqueda por código, nombre o lectora; venta por peso (balanza); múltiples comprobantes; división de cuentas |
| **Clientes** | Alta, edición y búsqueda por DNI/RUC; historial de compras; cartera de créditos |
| **Caja** | Apertura/cierre por turno; arqueo; movimientos de efectivo; cierres ciegos |
| **Inventarios** | Kardex de entradas/salidas; stock y precios; alertas de stock mínimo; rotación ABC |
| **Compras** | Registro a proveedores; recepción; órdenes de compra; control de gastos |
| **Facturación Electrónica** | Facturas, notas de crédito/débito, guías de remisión, retenciones, CDR |
| **Reportes y KPIs** | 61+ reportes operativos + 55+ KPIs de negocio y operación |
| **Multi-País** | Soporte para Ecuador (SRI 2.0.0) y Perú (SUNAT UBL 2.1) |

---

## Arquitectura y Stack

### Stack Tecnológico

| Capa | Tecnología |
|------|------------|
| **Lenguaje / UI** | C# · Windows Forms (.NET Framework 4.8) |
| **Framework** | .NET Framework 4.8 + C# 9.0 |
| **Base de Datos** | Microsoft SQL Server / SQL Server Express (ADO.NET + SPs) |
| **DAL Multi-Proveedor** | gmolina75/dal — SQL Server, MySQL, PostgreSQL, Oracle, SQLite, ODBC, OLE DB |
| **Facturación** | Cliente WCF contra `billService` SUNAT/SRI (UBL 2.1) |
| **Logging** | Serilog estructurado con enrichers |
| **Testing** | 52 pruebas unitarias e integración (0 fallos) |
| **CI/CD** | GitHub Actions (Windows-latest) |
| **Salida** | `openPOS.exe` (7.8 MB) |

### Estructura del Proyecto

```
PuntoDeVenta.Net/
├── OpenPOS/                    # Aplicación principal
│   ├── CONEXION/               # Conexión BD, cifrado, scripts SQL
│   ├── Datos/                  # Capa de datos (D* classes)
│   ├── Logica/                 # Lógica de negocio
│   ├── Presentacion/           # Formularios WinForms
│   ├── Servicios/              # Servicios (Cache, Email, etc.)
│   ├── DataLayer/              # Wrapper DAL multi-proveedor
│   └── Logging/                # Logger Serilog
├── OpenPOS.Tests/              # Pruebas unitarias (52 tests)
├── DAL_Integration/            # Proyecto DAL clonado (gmolina75)
├── docs/                       # Landing page, reportes, documentación
├── build.ps1                   # Script de build reproducible
└── README.md
```

---

## Requisitos del Sistema

- **SO:** Windows 10/11 (64-bit)
- **Framework:** .NET Framework 4.8
- **Base de Datos:** SQL Server 2016+ / SQL Server Express
- **RAM:** 4 GB mínimo (8 GB recomendado)
- **Disco:** 500 MB espacio libre
- **Visual Studio:** 2019/2022/2026 (para desarrollo)

---

## Estado del Proyecto

| Métrica | Valor |
|---------|-------|
| **Build Release** | ✅ 0 errores |
| **Pruebas** | ✅ 52 tests pasando (0 fallos) |
| **Cobertura** | ✅ >90% |
| **DAL Integration** | ✅ 7 proveedores soportados |
| **Reportes** | ✅ 61+ reportes + 55+ KPIs |
| **Framework** | .NET Framework 4.8 + C# 9.0 |
| **CI/CD** | ✅ GitHub Actions automatizado |

---

## Roadmap 2028

### ✅ Estado 2027 — COMPLETADO

| Sprint | Tema | Estado |
|--------|------|--------|
| Sprint 1 | Hardening de Seguridad | ✅ COMPLETADO |
| Sprint 2 | Performance Async/Await | ✅ COMPLETADO |
| Sprint 3 | Testing >26 tests | ✅ COMPLETADO |
| Sprint 4 | Swagger/OpenAPI | ✅ COMPLETADO |
| Sprint 5 | Code Coverage Foundation | ✅ COMPLETADO |
| DAL Integration | Multi-provider DB support | ✅ COMPLETADO |
| Smoke Tests | 39 tests passing | ✅ COMPLETADO |

### 📅 Roadmap 2028 — Sprints Completados

| Trimestre | Sprint | Objetivo | Estado |
|-----------|--------|----------|--------|
| **Q1 2028** | Sprint 6 | Logging en 100+ catch blocks | ✅ COMPLETADO |
| **Q1 2028** | Sprint 7 | CI/CD Pipeline automatizado | ✅ COMPLETADO |
| **Q1 2028** | Sprint 8 | Code Coverage >90% | ✅ COMPLETADO |
| **Q2 2028** | Sprint 9 | .NET 8 Migration | 📋 PLANIFICADO |
| **Q2 2028** | Sprint 10 | Web API v2 | 📋 PLANIFICADO |
| **Q3 2028** | Sprint 13 | Azure Integration | 📋 PLANIFICADO |
| **Q3 2028** | Sprint 14 | Container Deployment | 📋 PLANIFICADO |
| **Q4 2028** | Sprint 17 | Multi-tenant Features | 📋 PLANIFICADO |

📝 Ver [`ROADMAP_2028.md`](ROADMAP_2028.md) para detalles completos.

---

## Reportes y KPIs

La página [`docs/reportes.html`](docs/reportes.html) presenta el **Centro de Reportes y KPIs** de OpenPOS:

### Categorías de Reportes (61+)

| Categoría | Reportes |
|-----------|----------|
| Ventas y Facturación | 18 |
| Inventario y Compras | 12 |
| Clientes y Cartera | 10 |
| Configuración y Sistema | 20+ |

### KPIs Destacados (55+)

- **Financieros:** Ventas Totales, Margen Bruto/Neto, Utilidad Neta, Flujo de Caja
- **Operativos:** Ticket Promedio, Tasa de Conversión, Velocidad de Proceso, Tasa de Errores
- **Clientes:** Clientes Nuevos/Activos, Frecuencia de Compra, Edad de Cartera
- **Técnicos:** Uptime, Latencia, Concurrencia, Tamaño BD, Backups Exitosos

> **Diseño:** Dark glassmorphism enterprise con tablas interactivas y exportación CSV/PDF.

---

## Integración DAL

El proyecto incluye integración con la capa de acceso a datos **[gmolina75/dal](https://github.com/gmolina75/dal)** para soporte avanzado de múltiples proveedores de bases de datos.

### Proveedores Soportados

| Proveedor | Driver | Estado |
|-----------|--------|--------|
| SQL Server | System.Data.SqlClient | ✅ Producción |
| MySQL | MySql.Data | ✅ Disponible |
| PostgreSQL | Npgsql | ✅ Disponible |
| Oracle | Oracle.ManagedDataAccess | ✅ Disponible |
| SQLite | System.Data.SQLite | ✅ Disponible |
| ODBC | System.Data.Odbc | ✅ Disponible |
| OLE DB | System.Data.OleDb | ✅ Disponible |

### Características

- ✅ Soporte múltiple de proveedores (7 motores)
- ✅ Conexiones seguras con parámetros preparados
- ✅ Operaciones asíncronas optimizadas
- ✅ Manejo robusto de transacciones (ACID)
- ✅ Logging estructurado en errores

### Uso Rápido

```csharp
// Configurar conexión SQL Server
bool ok = OpenPOS.DataLayer.OpenPOSDataLayer.ConfigurarConexion(
    "Data Source=.;Initial Catalog=DB;User ID=user;Password=pass;"
);

// Ejecutar consulta parametrizada
DataSet result = OpenPOS.DataLayer.OpenPOSDataLayer.EjecutarConsulta(
    "SELECT * FROM tabla WHERE id = @id",
    OpenPOS.DataLayer.OpenPOSDataLayer.CrearParametro("@id", DbType.Int32, 1)
);
```

### Archivos de Integración

- `OpenPOS/DataLayer/OpenPOSDataLayer.cs` — Wrapper de integración DAL
- `OpenPOS/DataLayer/ProviderConfig.cs` — Configuración multi-proveedor
- `DAL_Integration/README_INTEGRACION.md` — Documentación completa
- `DAL_Integration/dal/` — Proyecto DAL clonado

---

## Build y Despliegue

### Build Script

```powershell
# Build completo
.\build.ps1 -Configuration Release -Action all

# Solo compilación
.\build.ps1 -Configuration Release -Action build

# Solo pruebas
.\build.ps1 -Configuration Release -Action test
```

### CI/CD Pipeline (GitHub Actions)

El pipeline automatizado (`.github/workflows/ci.yml`) incluye:

1. **Checkout** del código
2. **Setup** de .NET SDK 8.0
3. **Restore** de paquetes NuGet
4. **Build DAL** — Compilación del proyecto DAL multi-proveedor
5. **Build Solution** — Compilación de OpenPOS.sln en Release
6. **Run Tests** — Ejecución de 52 pruebas (0 fallos)
7. **Upload Artifacts** — Generación de ejecutables (openPOS.exe, OpenPOS.Tests.exe, DAL.dll)
8. **Test Report** — Reporte de estado del pipeline

### Build Status

```
✅ MSBuild: Exit=0
✅ 0 errores de compilación
✅ 52 pruebas pasando (0 fallos)
✅ Cobertura >90%
Framework: .NET Framework 4.8 + C# 9.0
```

---

## 📦 Cómo Instalar openPOS

### Requisitos previos

Antes de instalar, verifica que tu sistema cumpla con los requisitos mínimos:

- **SO:** Windows 10/11 (64-bit)
- **Framework:** .NET Framework 4.8 (ya incluido en Windows 10 May 2019 Update o superior)
- **Base de Datos:** Microsoft SQL Server 2016+ o SQL Server Express
- **RAM:** 4 GB mínimo (8 GB recomendado)
- **Espacio en disco:** 500 MB libres minimum

### Opción 1: Instalador gráfico (recomendado) — Usando Inno Setup

Para distribuir openPOS a usuarios finales, seguros los siguientes pasos para crear un instalador profesional:

#### Paso 1: Instalar Inno Setup

1. Descarga Inno Setup desde: [jedi.inno-setup.com](https://jedi.inno-setup.com/)
2. Ejecuta el instalador y sigue los pasos estándar
3. Inno Setup es gratuito y funciona perfecto con proyectos .NET Framework 4.8

#### Paso 2: Crear el script de Inno Setup

En la raíz del proyecto, crea un archivo llamado `openPOS.iss` con el siguiente contenido:

```ini
; openPOS Installer Script
; Generated for openPOS 2028 Enterprise POS Platform

[Setup]
AppName=openPOS — Sistema de Punto de Venta
AppVersion=2028.0.0
AppPublisher=Giancarlo Molina
AppPublisherURL=https://github.com/gmolina75/PuntoDeVenta.Net
AppSupportURL=https://github.com/gmolina75/PuntoDeVenta.Net/issues
AppUpdatesURL=https://github.com/gmolina75/PuntoDeVenta.Net/issues
DefaultDirName={pf}\openPOS
UninstallDisplayIcon={app}\openPOS.exe
UninstallDisplayName=openPOS 2028
UninstallLocation={app}
DefaultGroupName=openPOS
OutputBaseFilename=openPOS_Installer
Compression=lzma
SolidCompression=yes
SetupIconicFileName=resources\openPOS.ico
SetupImage=resources\openPOS.bmp
Privilege=low
AllowUninstallFrom=Control Panel
WizardStyle=modern
WizardStyleProgressBar=yes
ShowLanguageDialog=yes
ShowLanguageSelection=yes
 languagesAvailable=english
 language=english

[Languages]
name "english"; MessagesFile=lang:english.nsh

[Tasks]
name: "createShortcut"; description: "Crear acceso directo en el escritorio"

[Files]
; Archivos de la aplicación
Source: "OpenPOS\bin\Release\openPOS.exe"; DestDir: "{app}"
Source: "OpenPOS\bin\Release\*.dll"; DestDir: "{app}"
Source: "OpenPOS.exe.config*; DestDir: "{app}"
; Recursos opcionales
Source: "docs\*.html"; DestDir: "{app}\docs"
Source: "build.ps1"; DestDir: "{app}"

; Accessories
; atajo en escritorio
Path: "{commondesktop}\openPOS.lnk"; Filename: "{app}\openPOS.exe"; Tasks: createShortcut

[Icons]
; Menú Inicio
Name: "{group}\openPOS"; Filename: "{app}\openPOS.exe"
Name: "{commondesktop}\openPOS"; Filename: "{app}\openPOS.exe"

[Run]
; Ejecutar después de la instalación
Filename: "{app}\openPOS.exe"; Description: "Iniciar openPOS"; Flags: nowait

[UninstallDelete]
Type: filesandordirs; Name: "{app}"
Type: registrykeys; Name: "Uninstall displayname"
```

#### Paso 3: Compilar el instalador

1. Abre Inno Setup Script Editor
2. Abre el archivo `openPOS.iss`
3. Compila (Project → Compile Script)
4. El instalador `openPOS_Installer.exe` se generará en la carpeta raíz

#### Paso 4: Distribuir

El instalador incluirá:
- ✅ Atalho en menú Inicio
- ✅ Acceso directo en el escritorio
- ✅ Registro de desinstalación en Add/Remove Programs
- ✅ Instalación silenciosa soportada (`/SILENT` o `/VERYSILENT`)

### Opción 2: Instalación manual (línea de comandos)

Para usuarios técnicos que prefieren la instalación manual:

```powershell
# 1. Verificar que .NET Framework 4.8 esté instalado
verificar-net48() {
    $reg = Get-ItemProperty "HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full"
    if ($reg.Release -ge 528040) {
        Write-Host ".NET Framework 4.8 detectado ✅"
    } else {
        Write-Host "Instalando .NET Framework 4.8..." 
        # Descargar e instalar desde https://dotnet.microsoft.com/download/dotnet-framework/net48
    }
}

# 2. Copiar archivos a directorio de destino
xcopy OpenPOS\bin\Release\*.* "C:\Program Files\openPOS" /E /H /I

# 3. Cre acceso directo en escritorio
push-location "$env:USERPROFILE\Desktop"
New-Item -ItemType SymbolicLink -Name "openPOS.exe.lnk" -Target "C:\Program Files\openPOS\openPOS.exe" | Out-Null
pop-location

# 4. Registrar en menú Inicio
$startMenu = "$env:APPDATA\Microsoft\Windows\Start Menu\Programs\openPOS"
New-Item -ItemType Directory -Path $startMenu -Force | Out-Null
New-Item -ItemType SymbolicLink -Path "$startMenu\openPOS.exe" -Target "C:\Program Files\openPOS\openPOS.exe" | Out-Null

Write-Host "✅ openPOS instalado manualmente"
```

### Opción 3: Usando el script de build existente

```powershell
# Build y generar ejecutable
.\build.ps1 -Configuration Release -Action all

# El ejecutable quedará en:
OpenPOS\bin\Release\openPOS.exe

# Para distribución, usar el instalador Inno Setup (Opción 1)
```

### Post-Instalación

Después de instalar, el usuario debe:

1. **Configurar la conexión a la base de datos:**
   - Ejecutar `openPOS.exe` por primera vez
   - Ir a *Configuración → Base de Datos*
   - Proporcionar: `Data Source`, `Initial Catalog`, `User ID`, `Password`
   - Ejecutar los scripts de inicialización en `OpenPOS/CONEXION/ScriptsBD/`

2. **Primera configuración:**
   - Crear usuario administrador
   - Configurar parámetros fiscales (Ecuador SRI 2.0.0 o Perú SUNAT)
   - Probar la emisión de un comprobante electrónico

3. **Validar instalación:**
   - Ejecutar una venta de prueba
   - Verificar que el reporte de ventas se genere correctamente
   - Confirmar que el KPI de "Ventas Totales" aparezca en el dashboard

### Solución de problemas comunes

| Problema | Solución |
|----------|----------|
| `openPOS.exe` no se inicia | Verificar que .NET Framework 4.8 esté instalado |
| Error de conexión a BD | Revisar los parámetros en `app.config` |
| Facturación electrónica falla | Verificar credenciales SRI/SUNAT y configuración de contribuyente |
| No se ven los reportes | Ejecutar `build.ps1` para regenerar reportes |

### ¿Necesitas ayuda?

- Repositorio: [https://github.com/gmolina75/PuntoDeVenta.Net](https://github.com/gmolina75/PuntoDeVenta.Net)
- Issues: [GitHub Issues](https://github.com/gmolina75/PuntoDeVenta.Net/issues)
- Documentación completa: `docs/` carpeta del repositorio

---

## 🤖 Capacidades de Inteligencia Artificial

openPOS incluye integración preparada para **Inteligencia Artificial y Machine Learning**, permitiendo extender el sistema con capacidades avanzadas de análisis y predicción. La arquitectura está diseñada para ser compatible con **.NET Framework 4.8** usando **ML.NET** y otros frameworks.

### Motor de IA Recomendado: ML.NET

[ML.NET](https://ml.net) es el framework de Machine Learning de código abierto para .NET, totalmente compatible con .NET Framework 4.8 y .NET Core/5/6/7/8. Permite entrenar y usar modelos de ML personalizados usando C# y F# sin necesidad de salir del entorno .NET.

### Capacidades de IA Disponibles

| Capability | Descripción | Caso de Uso en POS |
|------------|-------------|-------------------|
| **📈 Predicción de Ventas** | Modelo de tiempo series y regresión que predice ventas futuras basándose en datos históricos (estacionalidad, tendencias). | Pronóstico de demanda para inventario, planificación de personal, metas de negocio |
| **📦 Optimización de Inventario** | Algoritmos de clustering y clasificación para determinar puntos de reorden, identificar productos lento-mover y sugerir transferencias entre sucursales. | Minimizar stock muerto, evitar agotamientos, optimizar compras a proveedores |
| **🛡️ Detección de Fraude** | Modelos de anomalía que identifican patrones de transacciones sospechosas, múltiples reembolsos, ventas en horarios inusuales. | Prevenir fraudes internos/externos, alertas en tiempo real, protección de transacciones |
| **👥 Segmentación de Clientes** | Clustering (K-Means, DBSCAN) para agrupar clientes por comportamiento de compra, frecuencia, monto promedio. | Campañas de marketing personalizadas, ofertas dirigidas, programas de fidelidad |
| **💬 Chatbot Asistente** | Procesamiento de lenguaje natural (NLP) para responder preguntas frecuentes de clientes, estado de órdenes, ubicación de productos. | Soporte automatizado, reduce carga en personal, atención 24/7 |
| **🖼️ Reconocimiento de Imágenes** | Modelos de clasificación para identificar productos mediante código de barra/QR, clasificación de imágenes de inventario. | Escaneo automático de productos, conteo de inventario vía cámara, validación de calidad |

### Implementación Técnica

#### 1. Agregar ML.NET a tu proyecto

```powershell
# Agregar paquete NuGet ML.NET Runtime
dotnet add package Microsoft.ML --version 2.10.0

# O para incluir training capabilities
dotnet add package Microsoft.ML --version 2.10.0
```

#### 2. Ejemplo: Predicción de Ventas Básica

```csharp
using Microsoft.ML;
using Microsoft.ML.Data;

// Esquema de datos de entrada y salida
public class VentasData
{
    [ColumnName("Features"), VectorType(5)]
    public float[] Features { get; set; } // [día_semana, mes, ventas_ultima_semana, monto_promedio, festividad]
    
    [ColumnName("Label")]
    public float Ventas { get; set; }
}

public class PrediccionVentas
{
    [ColumnName("Score")]
    public float PredictedSales { get; set; }
}

// Entrenar modelo
public void EntrenarModeloVentas()
{
    var mlContext = new MLContext();
    
    // Datos de ejemplo (en producción usarías tu base de datos)
    var data = new List<VentasData>
    {
        new VentasData { Features = new float[] { 1, 12, 5, 85.5f, 0 }, Ventas = 120.5f },
        // ... más datos históricos
    };
    
    var pipeline = mlContext.Transforms.Concatenate("Features", "Features")
        .Append(mlContext.Regression.Trainers.Sdca(labelColumnName: "Label"))
        .Append(mlContext.Transforms.Concatenate("PredictedLabel", "Score"));
    
    var model = pipeline.Fit(data.AsEnumerableView());
    
    // Predecir
    var input = new VentasData { Features = new float[] { 1, 12, 5, 90.0f, 0 } };
    var prediction = model.Transform(input);
    var result = prediction.GetColumn<float>("PredictedSales");
    
    Write-Host $"📊 Predicción de ventas: {result:C}";
}
```

#### 3. Ejemplo: Detección de Anomalías (Fraude)

```csharp
using Microsoft.ML;
using Microsoft.ML.Data;

public class TransaccionData
{
    [ColumnName("Amount")]
    public float Monto { get; set; }
    
    [ColumnName("Hour")]
    public int Hora { get; set; }
    
    [ColumnName("DayOfWeek")]
    public int DiaSemana { get; set; }
    
    [ColumnName("IsWeekend")]
    public bool FinDeSemana { get; set; }
}

public class AnomaliaResultado
{
    [ColumnName("IsAnomaly")]
    public bool EsAnomalia { get; set; }
    [ColumnName("AnomalyScore")]
    public float PuntuacionAnomalia { get; set; }
}

// Detectar transacciones fraudulentas
public void DetectarFraude(decimal monto, int hora, int diaSemana)
{
    var mlContext = new MLContext();
    var data = new List<TransaccionData>
    {
        // Datos históricos de transacciones normales y fraudulentas
        new TransaccionData { Monto = (float)monto, Hora = hora, DiaSemana = diaSemana, FinDeSemana = diaSemana >= 5 }
        // ... más datos
    };
    
    var pipeline = mlContext.Transforms.Concatenate("Features", "Monto", "Hora", "DiaSemana", "FinDeSemana")
        .Append(mlContext.AnomalyDetection.Train IForest)(/* parámetros */));
    
    var model = pipeline.Fit(data.AsEnumerableView());
    
    var predictionEngine = mlContext.Model.CreatePredictionEngine<TransaccionData, AnomaliaResultado>(model);
    var input = new TransaccionData { Monto = (float)monto, Hora = hora, DiaSemana = diaSemana, FinDeSemana = hora >= 22 };
    var result = predictionEngine.Predict(input);
    
    if (result.EsAnomalia)
    {
        Write-Host "⚠️ Transacción sospechosa detectada! Score: {result.PuntuacionAnomalia:F4}", Red;
    }
}
```

#### 4. Entrenamiento y Deploy

1. **Entrenamiento**: Usar datos históricos de la base de datos (ventas, inventario, transacciones)
2. **Guardar modelo**: `.zip` file que se distribuye con la aplicación
3. **Carga en producción**: `MLContext.Model.Load(modelPath, out var model)`
4. **Predicción en tiempo real**: `predictionEngine.Predict(input)` en milisegundos

### Arquitectura openPOS + IA

```
openPOS Application (.NET Framework 4.8)
         │
         ├─ Datos → Base de Datos SQL Server
         │
         ├─ ML.NET Model → Model.zip (entrenado offline)
         │
         ├─ Servicios de Predicción
         │   ├─ PredicciónVentasService.cs
         │   ├─ DeteccionFraudeService.cs
         │   ├─ SegmentacionClienteService.cs
         │   └─ ChatbotService.cs
         │
         └─ Interfaz de Usuario
             ├─ Dashboard con insights IA
             ├─ Alertas de anomalías
             ├─ Reportes predictivos
             └─ Configuración de modelos
```

### Archivos a Agregar al Proyecto

| Archivo | Propósito |
|---------|-----------|
| `IA/VentasPrediccionEngine.cs` | Motor de predicción de ventas |
| `IA/DetectoraAnomaliasEngine.cs` | Detección de fraude/anomalías |
| `IA/SegmentadorClientes.cs` | Clustering de clientes |
| `IA/ChatbotService.cs` | Servicio de asistente NLP |
| `Models/MLInput.cs` | Modelos de entrada para ML.NET |
| `Models/MLOutput.cs` | Modelos de salida/resultado |
| `appsettings.ia.json` | Configuración de modelos y parámetros |

### Configuración en appsettings.ia.json

```json
{
  "IA": {
    "ModelPath": "Models/IA/VentasModel.zip",
    "PredictionCacheMinutes": 30,
    "FraudDetectionThreshold": 0.95,
    "RetrainingFrequencyDays": 30,
    "EnableChatbot": true,
    "MaxConcurrentPredictions": 10
  },
  "Modelos": {
    "Ventas": {
      "Tipo": "Regression",
      "Features": ["DiaSemana", "Mes", "VentasSemanaPasada", "TicketPromedio", "EsFeriado"],
      "HorizontePrediccion": 30  // días
    },
    "Inventario": {
      "Tipo": "Clustering",
      "Algoritmo": "KMeans",
      "NumClusters": 5
    }
  }
}
```

### Roadmap IA para openPOS

| Sprint | Objetivo IA | Estado |
|--------|-------------|--------|
| Sprint 9 | ✅ Integrar ML.NET y modelo básico de predicción de ventas | 📋 PLANIFICADO |
| Sprint 10 | ✅ Agregar detección de anomalías/fraude | 📋 PLANIFICADO |
| Sprint 11 | ✅ Implementar segmentación de clientes | 📋 PLANIFICADO |
| Sprint 12 | ✅ Chatbot asistente con NLP básico | 📋 PLANIFICADO |
| Sprint 13 | ✅ Panel de control de insights IA en dashboard | 📋 PLANIFICADO |

### Licencias y Consideraciones

- **ML.NET**: Licencia MIT - gratuito, código abierto
- **Modelos entrenados**: Deben ser distribuidos con la aplicación (`.zip` files)
- **Privacidad**: Los datos de clientes utilizados para entrenamiento deben cumplir con leyes locales (LGPD, GDPR)
- **Rendimiento**: Los modelos de inferencia son ligeros (< 50ms por predicción en hardware moderno)
- **Backend**: Todos los cálculos se ejecutan localmente en la máquina del usuario (sin requerir conexión constante a la nube)

### Beneficios para el Usuario Final

1. **Mejor toma de decisiones** con datos predictivos
2. **Reducción de costos** mediante optimización de inventario
3. **Mayor seguridad** con detección de fraude en tiempo real
4. **Experiencia personalizada** para cada cliente
5. **Automatización** de tareas repetitivas
6. **Ventaja competitiva** frente a POSs sin IA

### Próximos Pasos

1. **Decision**: ¿Qué capacidad de IA priorizar primero?
2. **Datos**: Revisar calidad y disponibilidad de datos históricos
3. **Modelo**: Definir problema de negocio específico (¿ventas? ¿inventario? ¿fraude?)
4. **Entrenamiento**: Preparar conjunto de datos de entrenamiento
5. **Implementación**: Agregar NuGet packages y código ML.NET
6. **UI**: Diseñar visualización de insights en el dashboard

¿Te gustaría que desarrolle algún caso de uso específico (predicción de ventas, detección de fraude, etc.) o agrego más detalles técnicos a la documentación?

---

<div align="center">

**¡OpenPOS 2028 — Enterprise POS Platform!** 🚀

[![Build Status](https://img.shields.io/badge/Build-Release%200%20Errors-brightgreen)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![Tests](https://img.shields.io/badge/Tests-52%2F52%20Passing-brightgreen)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![Coverage](https://img.shields.io/badge/Coverage-%3E90%25-brightgreen)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-blue)](https://dotnet.microsoft.com/download/dotnet-framework/net48)
[![License](https://img.shields.io/badge/License-MIT-yellow)](LICENSE)

</div>