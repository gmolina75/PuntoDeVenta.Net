# 📋 API Documentation - OpenPOS WebApi

## Swagger/OpenAPI

La API está documentada con Swagger/OpenAPI y está disponible en:

- **v1:** `/swagger/v1/swagger.json`
- **v2:** `/swagger/v2/swagger.json`

## Base URL

```
https://localhost:5001
```

## Endpoints AI (AIController)

### 📊 Predicción de Ventas

**POST** `/api/ai/prediccion/ventas`

Predice ventas futuras basado en datos históricos y factores externos.

**Request Body:**
```json
{
  "fechaBase": "2024-01-01",
  "ventasHistoricas": [1000.00, 1200.50, 980.75],
  "producto": "Aceite de Cocina",
  "canal": "tienda_1",
  "promocionesActivas": 2,
  "temperaturaPromedio": 22.5
}
```

**Response:**
```json
{
  "prediccion": 1500.00,
  "confianza": 0.85,
  "fechaObjetivo": "2024-01-08",
  "factoresConsiderados": ["historial", "promociones", "estacionalidad"]
}
```

---

### 🎯 Recomendaciones de Productos

**POST** `/api/ai/recomendaciones`

Obtiene recomendaciones de productos basadas en el análisis de compras previas.

**Request Body:**
```json
{
  "productosSComprados": [
    {
      "codigo": "PROD001",
      "nombre": "Aceite de Cocina",
      "precio": 25.50
    }
  ],
  "categoria": "alimentos",
  "limite": 5
}
```

**Response:**
```json
[
  {
    "codigo": "PROD002",
    "nombre": "Harina de Maíz",
    "precio": 18.00,
    "categoriaIA": "Alimentos",
    "segmento": "Económica",
    "nivelPopularidad": 90,
    "precioRecomendado": 17.10
  }
]
```

---

### 💰 Optimización de Precios

**POST** `/api/ai/optimizacion/precio`

Calcula el precio óptimo basado en demanda histórica y elasticidad.

**Request Body:**
```json
{
  "precioActual": 25.50,
  "demandaHistorica": 100,
  "elasticidad": 1.5
}
```

**Response:**
```json
{
  "precioOptimo": 23.50,
  "demandaEstimada": 115,
  "ingresosMaximizados": 2702.50
}
```

---

### 📦 Análisis de Inventario

**POST** `/api/ai/analisis/inventario`

Analiza el inventario y detecta problemas de stock.

**Request Body:**
```json
[
  {
    "codigo": "PROD001",
    "nombre": "Aceite de Cocina",
    "stock": 50,
    "stockMinimo": 20,
    "ventasMensuales": 300
  }
]
```

**Response:**
```json
[
  {
    "codigo": "PROD001",
    "nombre": "Aceite de Cocina",
    "stockActual": 50,
    "stockPrevisto": 35,
    "fechaPrevisualizacion": "2024-01-15",
    "accionRecomendada": "Mantener",
    "razon": "Stock adecuado"
  }
]
```

---

### ⚠️ Detección de Anomalías

**POST** `/api/ai/detectar/anomalias`

Detecta ventas anómales que podrían indicar fraude o errores.

**Request Body:**
```json
{
  "fechas": ["2024-01-01", "2024-01-02"],
  "ventasDiarias": [1000.00, 5000.00]
}
```

**Response:**
```json
[
  {
    "fecha": "2024-01-02",
    "valor": 5000.00,
    "tipo": "outlier_alto",
    "gravedad": "alta",
    "mensaje": "Venta anormalmente alta - posible fraude o error"
  }
]
```

---

### 🛒 Clasificación de Productos

**POST** `/api/ai/clasificacion/productos`

Clasifica productos en categorías y segmentos.

**Request Body:**
```json
[
  {
    "codigo": "PROD001",
    "nombre": "Aceite de Cocina Premium",
    "precio": 25.50
  }
]
```

---

### 📈 Previsión de Stock

**POST** `/api/ai/prevision/stock`

Predice el stock necesario para los próximos días.

**Request Body:**
```json
[
  {
    "codigo": "PROD001",
    "nombre": "Aceite de Cocina",
    "stock": 50,
    "stockMinimo": 20,
    "ventasMensuales": 300
  }
]
```

---

## Endpoints de Salud

### 🔍 Health Check

**GET** `/api/health`

Verifica el estado de la API y sus dependencias.

**Response:**
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:01.1234567",
  "checks": [
    {
      "name": "database",
      "status": "Healthy",
      "description": "Conexión exitosa a la base de datos",
      "duration": "00:00:00.5000000",
      "data": {}
    }
  ],
  "timestamp": "2024-01-01T12:00:00Z",
  "version": "2026.1.0"
}
```

---

## Seguridad

### Headers de Seguridad

La API incluye headers de seguridad en todas las respuestas:

- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `X-XSS-Protection: 1; mode=block`
- `Content-Security-Policy: default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:;`
- `Strict-Transport-Security: max-age=31536000; includeSubDomains`

---

## Rate Limiting

La API implementa rate limiting:

- **Límite:** 100 peticiones por minuto
- **Límite por IP configurable**

---

## CORS

La API soporta CORS para integración con PWA:

- Cualquier origen permitido (`SetIsOriginAllowed(origin => true)`)
- Headers, métodos y credenciales permitidos

---

## Versionamiento

- **v1:** Endpoints principales
- **v2:** Endpoints con mejoras y correcciones de API

---

## Ejemplo de Uso con Swagger UI

```javascript
// Usar Swagger UI para probar endpoints
fetch('https://localhost:5001/api/ai/prediccion/ventas', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    fechaBase: '2024-01-01',
    ventasHistoricas: [1000, 1200, 980],
    producto: 'Test',
    canal: 'tienda_1',
    promocionesActivas: 0,
    temperaturaPromedio: 0
  })
})
.then(response => response.json())
.then(data => console.log(data));
```

---

## Documentación Swagger

Visitar: http://localhost:5001/swagger