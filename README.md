# eFinac Mock API

Simula los endpoints de eFinac para pruebas de integración del RD#39191. Permite que FinacFx pruebe el flujo completo de autenticación y reportes de inversión sin depender del servidor real.

## Requisitos

- .NET 8 SDK

## Ejecutar

```bash
dotnet run
```

Puerto: `http://localhost:5200`
Swagger UI: `http://localhost:5200/swagger`

---

## Endpoints

### POST `/api/v1/Auth/login?targetService=Reporting`

**Body:**
```json
{
  "username": "test",
  "password": "test",
  "externalSystemId": 4
}
```

**Respuesta exitosa (200):**
```json
{ "success": true, "token": "<JWT>", "message": null }
```

**Respuesta fallida (200):**
```json
{ "success": false, "token": null, "message": "Credenciales inválidas" }
```

Reglas: cualquier `username` y `password` no vacíos generan un token válido.

---

### GET `/api/v1/investmentreports/offshore-bonus`

**Headers:** `Authorization: Bearer {token}`
**Query params:** `companyId=1&startDate=2026-01-01&endDate=2026-05-20`

**Respuesta (200):**
```json
[
  {
    "instrumentIdentifier": "143210",
    "instrumentType": "OperaciónRF",
    "concept": "Posición",
    "instrumentValue": 1025430.50,
    "currencyType": "USD"
  }
]
```

---

### GET `/api/v1/investmentreports/forwards-divisas`

**Headers:** `Authorization: Bearer {token}`
**Query params:** `companyId=1&startDate=2026-01-01&endDate=2026-05-20`

**Respuesta (200):**
```json
[
  {
    "instrumentIdentifier": "146419",
    "forwardType": "TMPesoDolar",
    "settlement": "Liquidación Por Diferencia (Non Delivery)",
    "position": "Compra",
    "nature": "Derecho",
    "currency": "USD"
  }
]
```

---

## Validaciones (400)

Ambos endpoints de reporte rechazan con `400` si:
- `companyId` está ausente o es ≤ 0
- `startDate` o `endDate` están ausentes o tienen formato inválido (`yyyy-MM-dd`)
- `endDate` es una fecha futura
- `endDate` es anterior a `startDate`

Devuelven `401` si el header `Authorization: Bearer` está ausente o el token es inválido/expirado.

---

## Datos mock

- **Bonos:** 16 registros — mezcla de USD, EUR, JPY; los 4 conceptos (Posición, Recibido, Entregado, Corto)
- **Forwards:** 12 registros — TMPesoDolar (USD) y Divisa vs Divisa (EUR, JPY, GBP); Compra/Venta
- Cada llamada devuelve entre **4 y 8 registros aleatorios** de la matriz correspondiente

## Token

- Expiración: 24 horas
- Clave de firma estática: `eFinacMockSecretKey2026!`
