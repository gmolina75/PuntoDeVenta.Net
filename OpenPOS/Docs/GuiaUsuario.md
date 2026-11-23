# 📖 Guía de Usuario - OpenPOS Universal 2026

## 📋 TABLA DE CONTENIDOS
1. [Instalación](#1-instalación)
2. [Interfaz Principal](#2-interfaz-principal)
3. [Módulos por Sector](#3-módulos-por-sector)
4. [Operaciones Comunes](#4-operaciones-comunes)
5. [Reportes y Análisis](#5-reportes-y-análisis)
6. [Solución de Problemas](#6-solución-de-problemas)

---

## 1. INSTALACIÓN ✨

### 1.1 Requisitos
- Windows 10/11 64-bit
- .NET Framework 4.8
- SQL Server 2016+
- Conexión a internet (para SRI)

### 1.2 Proceso de Instalación
1. Descargar el instalador desde GitHub
2. Ejecutar como Administrador
3. Seguir el asistente:
   - Seleccionar ubicación de instalación
   - Configurar base de datos
   - Crear usuario admin (usuario: admin, contraseña: admin123)
4. Reiniciar el sistema

### 1.3 Primer Inicio
```
URL: http://localhost:8080
Usuario: admin
Contraseña: admin123
```

---

## 2. INTERFAZ PRINCIPAL 🖥️

### 2.1 Estructura de la Panza
```
┌─────────────────────────────────────────────┐
│  [LOGO OPENPOS]                     [🔔]   │
│  ┌─────────────────────────────────────────┐│
│  │ VENDER │ MESAS │ HOTEL │ FARMACIA │ ...││
│  └─────────────────────────────────────────┘│
│                                              │
│  ┌──────────────────────────────────────────┐│
│  │         PANEL DE VISOR (CONTENIDO)       ││
│  └──────────────────────────────────────────┘│
│  ┌──────────────────────────────────────────┐│
│  │ Estación: [CAJA 1]   Usuario: [ADMIN]    ││
│  │ [Bloquear pantalla]   [Cerrar sesión]   ││
│  └──────────────────────────────────────────┘│
└─────────────────────────────────────────────┘
```

### 2.2 Modos de Vista
- **Dashboard**: Resumen general con KPIs
- **Operativo**: Funciones de venta/gestión
- **Gerencial**: Reportes y análisis

---

## 3. MÓDULOS POR SECTOR 🏪

### 3.1 🏨 HOTEL

#### Check-in
1. Click en botón "Hotel"
2. Seleccionar habitación disponible (color verde)
3. Ingresar datos del cliente
4. Agregar servicios extras (si aplica)
5. Confirmar y generar factura

#### Check-out
1. Seleccionar habitación ocupada (azul)
2. Verificar consumos extras
3. Calcular total
4. Imprimir factura SRI

#### Estados de Habitación
| Color | Estado | Acción |
|-------|--------|--------|
| 🟦 | Disponible | Asignar |
| 🔵 | Ocupada | Check-out |
| 🟡 | Reservada | Confirmar |
| ⚪ | Limpieza | Marcar lista |
| 🔴 | Mantenimiento | Reparar |

---

### 3.2 💊 FARMACIA

#### Registrar Medicamento
1. Botón "Farmacia" → Inventario
2. Agregar nuevo producto
3. Escanear código o ingresar manualmente
4. Agregar lote y fecha de vencimiento
5. Guardar con stock inicial

#### Vender con Control de Lotes
1. Buscar producto por código/nombre
2. Sistema verifica vigencia automáticamente
3. Desglosa por lotes (FIFO automático)
4. Genera ticket con información farmacéutica

#### Alertas Automáticas
- Lote próximo a vencer (30 días)
- Stock bajo crítico
- Medicamento vencido (bloqueo automático)

---

### 3.3 🛒 MINIMARKET

#### Ventas con Código de Barras
1. Escanear producto (lector USB o celular)
2. Sistema busca y agrega al carrito
3. Aplicar descuentos si son vigentes
4. Seleccionar forma de pago
5. Imprimir ticket y/o factura SRI

#### Control de Stock
- Vista por zonas de almacén
- Rotación de productos
- Alertas de reposición automática
- Historial de movimientos

#### Compras a Proveedores
1. Botón "Compras" → Nuevo
2. Seleccionar proveedor
3. Agregar productos con precios
4. Generar orden de compra
5. Recepción con escaneo de códigos

---

### 3.4 🔥 BOLERA

#### Gestión de Canchas
1. Botón "Bolera" → Panel de canchas
2. Estados visuales: Disponible/En Juego/Reservada
3. Reservar cancha por tiempo específico
4. Iniciar finalizar partida

#### Ranking de Jugadores
1. Registrar puntaje al finalizar juego
2. Sistema actualiza ranking automáticamente
3. Top 10 con fechas de récords
4. Exportar ranking a PDF

---

### 3.5 🎭 BOLETERÍA

#### Venta de Boletas
1. Botón "Boletería" → Evento
2. Seleccionar sección y asientos
3. Ver precios por sección
4. Generar boleta con código QR
5. Imprimir y/ó enviar por email

#### Verificación de Entrada
- Escanear código QR en entrada
- Sistema valida automáticamente
- Marca boleta como usada

---

## 4. OPERACIONES COMUNES ⚡

### 4.1 Venta Rápida
1. Click "Vender"
2. Escanear/escribir producto
3. Seleccionar cantidad
4. Cobrar (efectivo/tarjeta/QR)
5. Imprimir ticket

### 4.2 Generar Factura SRI
1. Botón "SUNAT" → Facturas
2. Seleccionar cliente (o crear nuevo)
3. Agregar items
4. Click "Generar XML"
5. Descargar XML y autorizar

### 4.3 Reportes Clave
```
- Ventas diarias
- Productos más vendidos
- Stock bajo
- Movimientos de caja
- Reporte de asistencia
```

---

## 5. REPORTES Y ANÁLISIS 📊

### 5.1 Dashboard Ejecutivo
```
┌─────────────────────────────────────────────┐
│  Ventas hoy: $1.245.60                     │
│  Clientes: 24                                │
│  Promedio ticket: $51.90                     │
│                                             │
│  [Gráfico ventas x hora]  [Top productos]   │
│  [Estado caja]        [Alertas]             │
└─────────────────────────────────────────────┘
```

### 5.2 Reportes Disponibles
- **Ventas**: Por día, semana, mes, personal
- **Productos**: Más vendidos, rotación, stock
- **Clientes**: Frecuencia, promedio gasto
- **Proveedores**: Costos, calidad, tiempos

### 5.3 Exportación
- PDF con logo personalizado
- Excel para análisis avanzado
- CSV para importación externa

---

## 6. SOLUCIÓN DE PROBLEMAS 🛠️

### 6.1 Conexión a Base de Datos
```
Error: "No se puede conectar a la base de datos"
Solución: Verificar connection string en appsettings.json
```

### 6.2 SRI no genera XML
```
Error: "Firma digital fallida"
Solución: Verificar certificado SRI y path en Configuraciones
```

### 6.3 Código de barras no lee
```
Posible causas:
- Lector USB no conectado
- Producto no existe en sistema
- Producto sin código asignado
```

### 6.4 Pantalla congelada
```
Solución:
- Ctrl + Shift + Esc → Verificar CPU
- Reiniciar aplicación
- Verificar conectividad SQL
```

---

## 📞 SOPORTE TÉCNICO

- 📧 Email: soporte@openpos.com
- 🌐 GitHub Issues: https://github.com/gmolina75/PuntoDeVenta.Net/issues
- 📱 WhatsApp Grupo: Comunidad OpenPOS

---

## 🎉 ¡BIENVENIDO AL FUTURO DE LA VENTA!

> **"OpenPOS 2026: La última Coca-Cola del desierto POS"**

© 2026 OpenPOS - Código abierto bajo licencia MIT