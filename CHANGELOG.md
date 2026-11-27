# Changelog

All notable changes to the OpenPOS project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2026.1.0] - 2026-11-27

### 🚀 Added - Febrero 2027

#### Async/Await Infrastructure
- **AsyncHelper.cs** - Generic retry pattern with exponential backoff
- **IServiceBase.cs** - Enhanced with async patterns
- **ServiceResult.cs** - Added async extension methods

#### Dashboard API
- **DashboardController.cs** - Complete statistics endpoint
- **VentaResumen, ProductoAlerta, ResumenFinanciero DTOs**
- **Top productos endpoints**
- **Alertas bajo stock**

### 🌐 Added - Marzo 2027

#### Multi-tenant Franquicias
- **FranquiciaService.cs** - Complete franchise management
- Multi-tienda support for chain stores
- Centralized data synchronization

#### SignalR Real-time
- **DashboardHub.cs** - Real-time notifications
- Nueva venta notifications
- Inventario actualizado events
- Estado de caja updates

#### PWA Capabilities
- **wwwroot/sw.js** - Service Worker for offline
- **wwwroot/manifest.json** - PWA manifest
- **wwwroot/index.html** - PWA landing page
- **wwwroot/offline.html** - Offline fallback

#### API Enhancements
- **BIController.cs** - Business Intelligence endpoints
- **PrediccionService.cs** - ML sales prediction
- KPIs and financial data export

### 🔒 Security - Enero 2027

#### OWASP Security Tests
- SQL Injection Prevention Tests
- XSS Input Sanitization Tests
- Password Hashing Verification (PBKDF2)
- AES-256 Encryption Tests
- Path Traversal Prevention
- Role-Based Access Control

#### Theme System
- **ThemeService.cs** - Dark/Light mode toggle
- System theme detection
- Persistent user preferences

### 🏥 Health Checks - Enero 2027

#### Enhanced Monitoring
- Database connectivity check
- Disk space monitoring
- Network connectivity
- CPU usage tracking
- SQL Server health check
- API endpoints health

#### JSON Response Format
- Structured health data
- Duration tracking
- Detailed descriptions

### 📦 Installer - Enero 2027

#### WiX Toolset
- **OpenPOS.wxs** - MSI installer template
- Desktop shortcuts
- Start menu entries
- Version 2026.1.0 metadata

### 🧪 Tests - Enero 2027

#### Security Testing
- 12 OWASP compliance tests
- Password hashing verification
- Encryption/decryption cycle tests
- SQL injection pattern detection

---

## [2025.12.0] - 2025-12-15

### Initial Features (Legacy)
- Core POS functionality
- SUNAT electronic invoicing
- Caja management
- Inventory control (Kardex)
- Barcode scanning support
- Receipt printing
- Multi-user with roles

---

[2026.1.0]: https://github.com/gmolina75/PuntoDeVenta.Net/compare/v2025.12.0...v2026.1.0