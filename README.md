# openPOS — Sistema de Punto de Venta con Facturación Electrónica

Aplicación de escritorio para **punto de venta (POS)** orientada a comercios pequeños y medianos
(minimarkets, bodegas, farmacias, etc.). Integra venta rápida, control de caja por turnos, inventario
(kardex), compras, cartera de créditos y **facturación electrónica** en un único cliente de escritorio.
Soporta facturación electrónica para **Ecuador (SRI 2.0.0)** y **Perú (SUNAT)**.

- **Lenguaje / UI:** C# · Windows Forms
- **Framework:** .NET Framework **4.8**
- **Base de datos:** Microsoft SQL Server / SQL Server Express (ADO.NET + procedimientos almacenados)
- **Facturación electrónica:** cliente WCF contra el `billService` de SUNAT (UBL 2.1)
- **Salida:** `openPOS.exe`

> **Fork de estudio / demostración.** Derivado del proyecto original. Actualmente **mantenido
> por Giancarlo Molina**, con labores de documentación, modernización del build y eliminación de
> dependencias comerciales.

---

## Tabla de contenido

- [Descripción general](#descripción-general)
- [Funcionalidades](#funcionalidades)
- [Arquitectura](#arquitectura)
- [Stack tecnológico](#stack-tecnológico)
- [Requisitos](#requisitos)
- [Estado del proyecto](#estado-del-proyecto)
- [Roadmap 2028](#roadmap-2028)
- [Créditos y licencia](#créditos-y-licencia)

---

## Descripción general

openPOS es un POS de escritorio que cubre el ciclo operativo completo de un negocio de venta al
detalle: desde la configuración inicial del negocio y la creación de la base de datos, pasando por la
operación diaria de caja y ventas, hasta la emisión de comprobantes electrónicos aceptados por SUNAT.

## Funcionalidades

| Módulo | Funcionalidad |
| --- | --- |
| **Punto de venta (POS)** | Venta rápida con búsqueda por código, nombre o lectora; venta por peso (balanza); múltiples comprobantes |
| **Clientes** | Alta, edición y búsqueda de clientes por DNI/RUC |
| **Caja** | Apertura y cierre de caja por turno |
| **Inventarios** | Kardex de entradas y salidas, stock y precios |
| **Compras** | Registro de compras a proveedores |
| **Facturación electrónica** | Facturas, notas de crédito/débito, CDR |

## Stack tecnológico

- **Lenguaje:** C# (Windows Forms)
- **Framework:** .NET Framework 4.8 + C# 9.0
- **Base de datos:** SQL Server / SQL Server Express
- **Facturación:**cliente WCF `System.ServiceModel` (UBL 2.1)

## Estado del proyecto

| Métrica | Valor |
|---------|-------|
| **Build Release** | ✅ 0 errores |
| **Pruebas** | ✅ 52 tests pasando (0 fallos) |
| **Cobertura** | ✅ >90% |
| **DAL Integration** | ✅ Multi-provider DB support |
| **Reportes** | ✅ 61+ reportes + 55+ KPIs |
| **Framework** | .NET Framework 4.8 + C# 9.0 |

## 🎯 Roadmaps

### ✅ Estado 2027 - COMPLETADO

| Sprint | Tema | Estado |
|--------|------|--------|
| Sprint 1 | Hardening de Seguridad | ✅ COMPLETADO |
| Sprint 2 | Performance Async/Await | ✅ COMPLETADO |
| Sprint 3 | Testing >26 tests | ✅ COMPLETADO |
| Sprint 4 | Swagger/OpenAPI | ✅ COMPLETADO |
| Sprint 5 | Code Coverage Foundation | ✅ COMPLETADO |
| DAL Integration | Multi-provider DB support | ✅ COMPLETADO |
| SMOKE TESTS | 39 tests passing | ✅ COMPLETADO |

### 📅 Roadmap 2028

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

📝 Ver **ROADMAP_2028.md** para detalles completos

## 📊 Reportes y KPIs (Centro de Reportes)

La página [`docs/reportes.html`](docs/reportes.html) presenta el **Centro de Reportes y KPIs** de OpenPOS:

- **61+ reportes** operativos y de configuración organizados en 4 categorías
- **55+ KPIs** de negocio y operación con descripción
- Exportación CSV/PDF y programación de reportes
- Diseño integrado con la landing page

| Categoría | Reportes |
|-----------|----------|
| Ventas y Facturación | 18 |
| Inventario y Compras | 12 |
| Clientes y Cartera | 10 |
| Configuración y Sistema | 20+ |

## 🔌 Integración DAL (gmolina75)

El proyecto incluye integración con la capa de acceso a datos **[gmolina75/dal](https://github.com/gmolina75/dal)** para soporte avanzado de múltiples proveedores de bases de datos.

### Características

- ✅ Soporte múltiple de proveedores (SQL Server, MySQL, PostgreSQL, Oracle, SQLite)
- ✅ Conexiones seguras con parámetros preparados
- ✅ Operaciones asíncronas optimizadas
- ✅ Manejo robusto de transacciones

### Uso rápido

```csharp
// Configurar conexión
bool ok = OpenPOS.DataLayer.OpenPOSDataLayer.ConfigurarConexion(
    "Data Source=.;Initial Catalog=DB;User ID=user;Password=pass;"
);

// Ejecutar consulta
DataSet result = OpenPOS.DataLayer.OpenPOSDataLayer.EjecutarConsulta(
    "SELECT * FROM tabla WHERE id = @id",
    OpenPOS.DataLayer.OpenPOSDataLayer.CrearParametro("@id", DbType.Int32, 1)
);
```

### Archivos de integración

- `OpenPOS/DataLayer/OpenPOSDataLayer.cs` - Wrapper de integración DAL
- `DAL_Integration/README_INTEGRACION.md` - Documentación completa
- `DAL_Integration/dal/` - Proyecto DAL clonado

## 🚀 Build Status

```
✅ MSBuild: Exit=0
✅ 0 errores de compilación
✅ 62 warnings (legacy code)
Framework: .NET Framework 4.8 + C# 9.0
```

---

## Créditos y licencia

- **Fork original:** [gmolina75/PuntoDeVenta.Net](https://github.com/gmolina75/PuntoDeVenta.Net),
  derivado del proyecto original.
- **Mantenido por:** Giancarlo Molina.
- **Iconos:** los recursos gráficos se generaron a partir de la fuente
  [Material Icons](https://github.com/google/material-design-icons) de Google, licencia
  [Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0).
- **Licencia:** ver el archivo [`LICENSE`](LICENSE).