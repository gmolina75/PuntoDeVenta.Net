# 🎬 Guion para Video Tutorial - OpenPOS 2026

## 📹 Video 1: Introducción y Instalación (5 min)

### Escena 1: Bienvenida (0:00 - 0:30)
```
Título: "OpenPOS Universal 2026 - Tu nuevo sistema POS"

 Narrador: "¡Hola! Bienvenido a OpenPOS, la última Coca-Cola del desierto POS. Un sistema completo, profesional y 100% gratis para hoteles, farmacias, minimarkets, boleras y eventos."

 Visual: Logo animado de OpenPOS con efecto de partículas
 Texto en pantalla: "La última Coca-Cola del desierto POS"
```

### Escena 2: Demostración (0:30 - 2:00)
```
 Narrador: "Vamos a ver cómo funciona en 30 segundos..."

 Visual: 
 - Pantalla de login
 - Dashboard con KPIs
 - Venta rápida escaneo
 - Factura SRI generada
 - Check-in hotelero

 Texto: "¡Todo en menos de 30 segundos!"
```

### Escena 3: Instalación (2:00 - 4:30)
```
 Paso 1: Descargar desde GitHub
 Paso 2: Ejecutar instalador
 Paso 3: Configurar base de datos
 Paso 4: Usuario admin por defecto
 Paso 5: Primer login

 Comando: git clone https://github.com/gmolina75/PuntoDeVenta.Net.git
```

### Escena 4: Cierre (4:30 - 5:00)
```
 Narrador: "¡Listo! Su POS profesional en minutos. Recuerden que OpenPOS es gratis, pero si le ahorra dinero, apreciamos su apoyo."

 Texto final: "💰 Donar: paypal.me/opospos"
```

---

## 🎥 Video 2: Módulo Hotel (4 min)

### Escena 1: Acceso (0:00 - 0:20)
```
 Narrador: "Para hoteles, seleccionamos el módulo 'Hotel' desde el menú principal."

 Visual: Click en botón "Hotel"
```

### Escena 2: Check-in (0:20 - 2:00)
```
 Paso 1: Ver mapa de habitaciones (colores estados)
 Paso 2: Click en habitación disponible (verde)
 Paso 3: Ingresar datos del cliente
 Paso 4: Agregar servicios (WiFi, toallas)
 Paso 5: Confirmar y generar factura

 Animación: Habitación cambia de verde → azul
```

### Escena 3: Check-out (2:00 - 3:30)
```
 Paso 1: Seleccionar habitación ocupada (azul)
 Paso 2: Ver detalles de estancia
 Paso 3: Calcular consumos extras
 Paso 4: Facturar y liberar habitación

 Visual: Factura SRI generada automáticamente
```

### Escena 4: Estados (3:30 - 4:00)
```
 Explicación de colores:
 🟦 Disponible - Lista para asignar
 🔵 Ocupada - En uso  
 🟡 Reservada - Cliente confirmado
 ⚪ Limpieza - En proceso
 🔴 Mantenimiento - No disponible
```

---

## 🎥 Video 3: Módulo Farmacia (4 min)

### Escena 1: Registro de Productos (0:00 - 1:30)
```
 Narrador: "La farmacia maneja lotes y fechas de vencimiento automáticamente."

 Paso 1: Agregar medicamento
 Paso 2: Registrar lote y fecha de vencimiento
 Paso 3: Precio y proveedor
 Paso 4: Stock inicial

 Visual: Campo "Fecha vencimiento" con alerta roja verde
```

### Escena 2: Ventas con Control (1:30 - 3:00)
```
 Paso 1: Buscar medicamento por código
 Paso 2: Sistema verifica vigencia automáticamente
 Paso 3: Muestra lotes disponibles (FIFO)
 Paso 4: Descuenta automáticamente por lote

 Mensaje: "Lote L001 tiene 15 unidades, vence 30/12/2026"
```

### Escena 3: Alertas (3:00 - 4:00)
```
 Notificación: "⚠️ Lote caducado: Ibuprofeno L003"
 Acción: "¿Qué desea hacer? [Descartar] [Registrar salida]"
```

---

## 🎥 Video 4: Minimarket con Códigos (4 min)

### Escena 1: Escaneo (0:00 - 1:00)
```
 Visual: Lector USB conectado
 Acción: Escanear producto → Aparece en pantalla

 Narrador: "Lee el código de barras y el sistema busca el producto."
```

### Escena 2: Precios Especiales (1:00 - 2:00)
```
 Configuración: "2x1 hasta 15/12/2026"
 Visual: Precio muestra "$2.50 -> $2.00"
 Automático: Sistema aplica descuento
```

### Escena 3: Compras y Proveedores (2:00 - 3:00)
```
 Paso 1: Desde menú "Compras" → Nuevo
 Paso 2: Seleccionar proveedor
 Paso 3: Escanear productos recibidos
 Paso 4: Actualiza stock automáticamente
```

### Escena 4: Rotación de Stock (3:00 - 4:00)
```
 Visual: Panel "Zonas" con colores
 Verde: Alta rotación
 Naranja: Media
 Rojo: Baja rotación

 Narrador: "Identifica qué productos necesitan reposición urgente."
```

---

## 🎥 Video 5: Boletería de Eventos (4 min)

### Escena 1: Crear Evento (0:00 - 1:00)
```
 Paso 1: Nuevo evento → Concierto Rock
 Paso 2: Fecha, hora, ubicación
 Paso 3: Precios por sección
 Paso 4: Agregar asientos

 Visual: Generador automático de asientos
```

### Escena 2: Venta de Boletas (1:00 - 2:30)
```
 Paso 1: Seleccionar evento
 Paso 2: Elegir sección (Palco $100, Platea $50)
 Paso 3: Seleccionar asientos disponibles
 Paso 4: Generar boleta con QR

 Animación: QR generado y mostrado
```

### Escena 3: Validación en Entrada (2:30 - 3:30)
```
 Visual: Escanear QR en entrada
 Mensaje: "✓ Boleta válida - Concierto Rock - Asiento A-1"
 Acción: Marca boleta como usada
```

### Escena 4: Reportes (3:30 - 4:00)
```
 Gráfico: Asistencia por sección
 Estadística: % ocupación evento
 Ingresos totales generados
```

---

## 🎬 Recursos Necesarios

### Música de fondo
- Tema principal: Música electrónica positiva (royalty-free)
- Escenas técnicas: Fondo instrumental suave

### Imágenes/efectos
- Logo OpenPOS animado
- Transiciones suaves
- Resaltado de botones
- Animación de códigos de barras escaneados

### Herramientas sugeridas
- **CapCut** o **DaVinci Resolve** para edición
- **OBS Studio** para grabación
- **Canva** para gráficos

---

## 📊 Métricas de éxito del video

- 📈 Retención > 70%
- 👁️ Vistas objetivo: 1,000 en primera semana
- 💬 Comentarios positivos: > 50
- 💰 Conversiones donación: > 5% de visualizaciones

---

## 🚀 Call to Action final

```
Narrador: "Descargue OpenPOS hoy, es 100% gratis. Si le ahorra dinero, apúyelo con una donación voluntaria."

 Pantalla final:
 ┌─────────────────────────────────────────┐
 │                                         │
 │    "La última Coca-Cola del desierto   │
 │     POS"                               │
 │                                         │
 │    💻 github.com/gmolina75/PuntoDeVenta.Net
 │    💰 paypal.me/opospos                  │
 │                                         │
 │    [VER DOCUMENTACIÓN] [DONAR]          │
 │                                         │
 └─────────────────────────────────────────┘
```