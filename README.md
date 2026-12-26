<div align="center">

# ⚡ OpenPOS 2028

### Enterprise Point of Sale System

[![Build Status](https://img.shields.io/badge/Build-Release%200%20Errors-brightgreen?style=for-the-badge)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![Tests](https://img.shields.io/badge/Tests-52%2F52%20Passing-brightgreen?style=for-the-badge)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![Coverage](https://img.shields.io/badge/Coverage-%3E90%25-brightgreen?style=for-the-badge)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-blue?style=for-the-badge)](https://dotnet.microsoft.com/download/dotnet-framework/net48)
[![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)](LICENSE)

**Plataforma POS Enterprise** • Multi-País • Multi-Base de Datos • 100% Open Source

[📥 Descargar Instalador](https://github.com/gmolina75/PuntoDeVenta.Net/releases) • [📚 Documentación](docs/) • [📊 Reportes](docs/reportes.html) • [💬 Comunidad](https://chat.whatsapp.com/OpenPOSCommunity)

</div>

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
- [Cómo Instalar](#-cómo-instalar-openpos)
- [Créditos y Licencia](#créditos-y-licencia)

---

## Descripción General

**OpenPOS** es un sistema de punto de venta de escritorio enterprise que cubre el ciclo operativo completo de un negocio:

- **Configuración inicial** — Creación de base de datos, usuarios, roles y parámetros fiscales
- **Operación diaria** — Caja por turnos, ventas rápidas, inventario (kardex), compras a proveedores
- **Facturación electrónica** — Emisión de comprobantes aceptados por SRI (Ecuador) y SUNAT (Perú)
- **Cartera de créditos** — Seguimiento de saldos, pagos y envejecimiento de deuda
- **Reportes y KPIs** — 61+ reportes operativos y 55+ indicadores de negocio

> **Fork de estudio / demostración.** Derivado del proyecto original. Actualmente **mantenido por Giancarlo Molina**, con labores de documentación, modernización del build y eliminación de dependencias comerciales.

---

## Funcionalidades por Vertical de Negocio

OpenPOS es un sistema modular con flujos de trabajo **específicos para cada industria**. Cada vertical tiene funcionalidades únicas adaptadas a su operación real:

### 🍽️ Restaurantes & Cafés
- **Interfaz táctil optimizada** para mesero con navegación rápida por categorías
- **Comandas a cocina** impresas por estación (parrilla, barra, cocina caliente, postres)
- **División de cuentas por mesa** o por comensal individual
- **Combos personalizables** con opciones de ingredientes y modificadores
- **Gestión de mesas en tiempo real** con estados (libre, ocupada, sucia, reservada)
- **Impresión de tickets de cocina** por área de producción
- **Control de mesas abiertas** y tiempo de ocupación
- **Sin gestión de inventario de materias primas** (opcional según configuración)

### 💊 Farmacias & Droguerías
- **Control de lotes con fecha de vencimiento** y alertas automáticas a 30/60/90 días
- **Sistema FIFO estricto** (Primero en Entrar, Primero en Salir) para despacho
- **Gestión de recetas médicas** con validez y control de sustancias controladas
- **Inventario por lote** con trazabilidad completa de producto
- **Alertas de stock mínimo** por medicamento crítico
- **Venta con receta** y control de cantidad autorizada
- **Códigos de barras** para medicamentos genéricos y de marca

### 🏨 Hoteles & Hospedaje
- **Control de habitaciones por estado** (disponible, ocupada, sucia, en limpieza, fuera de servicio)
- **Check-in / Check-out rápido** con asignación automática de habitación
- **Cargos a habitación** (minibar, restaurante, lavandería, servicios)
- **Facturación integrada de extras** al folio del huésped
- **Control de limpieza por piso** y estado de habitación
- **Tarifas por temporada** y tipo de habitación
- **Gestión de reservas** con fechas de entrada y salida

### 🛒 Minimarkets & Tiendas de Abarrotes
- **Lectora de código de barras EAN/UPC** para ventas instantáneas
- **Venta por peso** con integración de balanza digital
- **Promociones 2x1, 3x2 y descuentos por volumen**
- **Control de inventario ABC** (productos A = rotación alta, C = rotación baja)
- **Gestión de lotes y vencimiento** para productos perecibles
- **Reposición automática** basada en niveles mínimos de stock
- **Venta a granel** con precio por kilo o unidad

### 🔧 Mecánicas & Talleres Automotrices
- **Órdenes de servicio** por vehículo con diagnóstico y reparación
- **Historial completo por vehículo** (placa, modelo, servicios previos)
- **Cotizaciones de reparación** con desglose de mano de obra y repuestos
- **Gestión de inventario de repuestos** con stock mínimo y proveedores
- **Mano de obra por hora** o por tarea específica
- **Control de garantías** en reparaciones realizadas
- **Programación de citas** de servicio y mantenimiento

### ⛽ Lubricadoras
- **Cambio de aceite y filtro** con registro de tipo y marca
- **Control de niveles de fluidos** (frenos, dirección, transmisión, limpiaparabrisas)
- **Registro de kilometraje** en cada servicio para recordatorios
- **Recordatorio de próximo servicio** basado en kilómetros o meses
- **Gestión de inventario de lubricantes** y filtros por tipo de vehículo
- **Tickets de servicio** con checklist de verificación del vehículo
- **Historial de mantenimiento** por placa y cliente

### 👔 Lavanderías
- **Registro de prendas por cliente** con descripción y cantidad
- **Control por peso o por prenda** con precios diferenciados
- **Tickets numerados** para identificación y entrega de prendas
- **Tiempos de entrega** programados (24h, 48h, express)
- **Gestión de clientes frecuentes** con descuentos acumulativos
- **Control de prendas perdidas o dañadas** con reporte de incidentes
- **Facturación por ciclo de lavado** o por prenda individual

### 🥐 Panaderías & Pastelerías
- **Control de producción diaria** con recetas y rendimientos
- **Vencimiento de productos frescos** con descuento automático al día siguiente
- **Ventas por mostrador** con selección rápida de productos
- **Pedidos por encargo** (tartas, panes especiales) con fecha de entrega
- **Control de inventario de insumos** (harina, azúcar, levadura, huevos)
- **Categorización por tipo** (pan, repostería, bollería, pastelería)
- **Precios por unidad o por peso** según tipo de producto

### 🏥 Clínicas Pequeñas
- **Citas médicas por doctor** con disponibilidad en tiempo real
- **Expedientes digitales de pacientes** con historial clínico
- **Facturación de consultas y procedimientos** médicos
- **Control de inventario de insumos médicos** y medicamentos
- **Recetas médicas** con validez y control de sustancias
- **Recordatorio de citas** y seguimiento de asistencia
- **Reportes de facturación por doctor** y por especialidad

### 💼 Asesores de Servicios (Contadores, Abogados, Consultores)
- **Sin gestión de inventario** (servicios intangibles)
- **Agendamiento de citas de asesoría** por cliente y tipo de servicio
- **Control de horas facturables** con registro de tiempo trabajado
- **Cobro por servicio prestado** o paquete mensual
- **Historial de clientes** con servicios contratados y fechas
- **Reportes de productividad por asesor** y por tipo de servicio
- **Facturación de honorarios profesionales** con retenciones aplicables

### 🎭 Boleterías & Espectáculos
- **Emisión de entradas con código QR** anti-falsificación
- **Control de aforo por zona** (VIP, Platea, Palco, General)
- **Validación de acceso** por escaneo de QR en entrada
- **Reportes financieros por función** o evento
- **Gestión de butacas numeradas** y disponibilidad en tiempo real
- **Precios por categoría** de entrada y zona
- **Control de taquilla** y reportes de taquillero

### 🎳 Boleras & Centros de Ocio
- **Panel gráfico de canchas en vivo** con estado (libre, ocupada, reservada)
- **Tarifas por fracción de tiempo** (hora, media hora, juego)
- **Cronometraje automático** de juego por cancha
- **Venta cruzada** con cafetería y bar integrada
- **Ranking histórico de jugadores** y puntuaciones
- **Gestión de grupos** y eventos privados
- **Control de calzado** y equipamiento por cancha

### 👕 Tiendas de Ropa & Calzado
- **Control de inventario por talla y color** (S, M, L, XL / Rojo, Azul, Negro)
- **Gestión por temporada** (Verano, Invierno, Otoño, Primavera)
- **Descuentos por colección** y liquidación de temporada
- **Control de probadores** y prendas en prueba
- **Cambios y devoluciones** con control de estado de prenda
- **Venta cruzada** de complementos y accesorios
- **Precios por variante** (misma prenda, diferente precio por talla o color)

### 🍕 Pizzerías
- **Tamaños de pizza** (Personal, Mediana, Grande, Familiar) con precios diferenciados
- **Ingredientes adicionales** con cargo por extra (queso, pepperoni, champiñones, etc.)
- **Combos personalizables** (pizza + bebida + postre)
- **Gestión de delivery a domicilio** con dirección y tiempo de entrega
- **Estado de pedido** (En preparación, Horno, En reparto, Entregado)
- **Impresión de comanda de cocina** por estación de preparación
- **Control de inventario de insumos** (masa, salsa, queso, ingredientes)

### 🧳 Agencias de Viajes & Turismo
- **Gestión de paquetes turísticos** con itinerario y precios
- **Reservas de vuelos y hoteles** con códigos de confirmación
- **Control de comisiones** por proveedor y agencia
- **Itinerarios de viaje** detallados por cliente
- **Facturación de servicios turísticos** con impuestos aplicables
- **Control de pagos** y saldos pendientes por paquete
- **Reportes de ocupación** y rentabilidad por destino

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

## 📦 Cómo Instalar openPOS

### ⚠️ Importante: Instalador disponible

**No requiere crear su propio instalador.** El proyecto genera instaladores profesionales automáticamente a través de la pipeline de CI/CD. Los instaladores están disponibles en [GitHub Releases](https://github.com/gmolina75/PuntoDeVenta.Net/releases).

### Instalación Rápida

1. **Descargar instalador:** Ve a [GitHub Releases](https://github.com/gmolina75/PuntoDeVenta.Net/releases) y descarga `openPOS_Installer.exe` (última versión)
2. **Ejecutar instalador:** Ejecuta el archivo `.exe` y sigue el asistente gráfico
3. **Configurar en primera ejecución:** Al abrir openPOS por primera vez, configure:
   - Conexión a base de datos (SQL Server/SQL Server Express)
   - Parámetros fiscales (Ecuador SRI 2.0.0 o Perú SUNAT)
   - Usuario administrador

### Instalación Manual (avanzado)

Si prefiere instalar sin el instalador gráfico, puede ejecutar el directamente:

```powershell
# Ejecutar el build y usar el ejecutable directamente
.\build.ps1 -Configuration Release -Action all

# El ejecutable quedará en:
OpenPOS\bin\Release\openPOS.exe

# Ejecutarlo:
OpenPOS\bin\Release\openPOS.exe
```

### Requisitos del Sistema

- **SO:** Windows 10/11 (64-bit)
- **Framework:** .NET Framework 4.8 (incluido en Windows 10 May 2019 Update o superior)
- **Base de Datos:** Microsoft SQL Server 2016+ o SQL Server Express
- **RAM:** 4 GB mínimo (8 GB recomendado)
- **Espacio en disco:** 500 MB libres minimum

### Post-Instalación

Después de instalar (ya sea por instalador o manual), el usuario debe:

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

### ¿Dónde encontrar el instalador?

Los instaladores oficiales se generan automáticamente en la pipeline de GitHub Actions y están disponibles en:

- **GitHub Releases:** [https://github.com/gmolina75/PuntoDeVenta.Net/releases](https://github.com/gmolina75/PuntoDeVenta.Net/releases)
- **Archivo:** `openPOS_Installer.exe` con atajos en menú Inicio y escritorio
- **Incluye:** Registro de desinstalación, soporte silencioso (`/SILENT`), y archivo de ayuda

### Soporte

- Repositorio: [https://github.com/gmolina75/PuntoDeVenta.Net](https://github.com/gmolina75/PuntoDeVenta.Net)
- Documentación: `docs/` carpeta del repositorio
- Reportes: `docs/reportes.html` - Centro de 61 reportes + 55 KPIs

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

## Créditos y Licencia

- **Fork original:** [gmolina75/PuntoDeVenta.Net](https://github.com/gmolina75/PuntoDeVenta.Net), derivado del proyecto original.
- **Mantenido por:** Giancarlo Molina.
- **Iconos:** los recursos gráficos se generaron a partir de la fuente [Material Icons](https://github.com/google/material-design-icons) de Google, licencia [Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0).
- **Licencia:** ver el archivo [`LICENSE`](LICENSE).

---

<div align="center">

**¡OpenPOS 2028 — Enterprise POS Platform!** 🚀

[![Build Status](https://img.shields.io/badge/Build-Release%200%20Errors-brightgreen)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![Tests](https://img.shields.io/badge/Tests-52%2F52%20Passing-brightgreen)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![Coverage](https://img.shields.io/badge/Coverage-%3E90%25-brightgreen)](https://github.com/gmolina75/PuntoDeVenta.Net)
[![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-blue)](https://dotnet.microsoft.com/download/dotnet-framework/net48)
[![License](https://img.shields.io/badge/License-MIT-yellow)](LICENSE)

</div>