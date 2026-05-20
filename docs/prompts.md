# Prompt — Mock API eFinac (RD#39191)

## Objetivo
Crear un proyecto ASP.NET Core Minimal API que simule los endpoints reales de eFinac. Simple, sin capas, sin pruebas unitarias. El objetivo es tener un servidor local contra el que FinacFx pueda probar el flujo completo.

---

## Contexto: contratos reales a respetar

### Autenticación — POST /api/v1/Auth/login

Query param obligatorio: `targetService=Reporting`

**Request body:**
```json
{
  "username": "usuario_efinac",
  "password": "contraseña",
  "externalSystemId": 4
}
```

**Respuesta exitosa (200):**
```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "message": null
}
```

**Respuesta fallida (200 con success false):**
```json
{
  "success": false,
  "token": null,
  "message": "Credenciales inválidas"
}
```

Reglas del mock:
- Si `username` y `password` no son nulos ni vacíos → éxito, genera JWT
- Si alguno está vacío o nulo → `success: false`
- `targetService=Reporting` en query param — si no viene, igual responde (el mock no lo valida estrictamente)
- El JWT se genera con `System.IdentityModel.Tokens.Jwt` usando clave estática `"eFinacMockSecretKey2026!"`, expiración 24h

---

### Bonos Offshore — GET /api/v1/investmentreports/offshore-bonus

**Headers:** `Authorization: Bearer {token}`

**Query params:**
| Param | Tipo | Obligatorio |
|-------|------|:-----------:|
| `companyId` | int | ✅ |
| `startDate` | string (yyyy-MM-dd) | ✅ |
| `endDate` | string (yyyy-MM-dd) | ✅ |

**Validaciones que debe rechazar con 400:**
- `companyId` ausente o ≤ 0
- `startDate` ausente
- `endDate` ausente
- `endDate` es fecha futura
- `endDate` anterior a `startDate`

**401** si el header `Authorization: Bearer` está ausente o el token es inválido.

**Estructura de cada registro en la respuesta:**
```json
{
  "instrumentIdentifier": "143210",
  "instrumentType": "OperaciónRF",
  "concept": "Posición",
  "instrumentValue": 1025430.50,
  "currencyType": "USD"
}
```

---

### Forwards Divisas — GET /api/v1/investmentreports/forwards-divisas

Mismos headers, mismos query params, mismas validaciones que Bonos.

**Estructura de cada registro:**
```json
{
  "instrumentIdentifier": "146419",
  "forwardType": "TMPesoDolar",
  "settlement": "Liquidación Por Diferencia (Non Delivery)",
  "position": "Compra",
  "nature": "Derecho",
  "currency": "USD"
}
```

---

## Estructura del proyecto

```
eFinacMockApi/
├── eFinacMockApi.csproj
├── Program.cs          ← toda la lógica aquí
├── MockData.cs         ← matrices de bonos y forwards
└── README.md
```

Un solo archivo `Program.cs` con Minimal API. Sin controllers, sin capas adicionales.

---

## Matrices predispuestas — MockData.cs

### Bonos (mínimo 15 registros)

Debe incluir:
- Al menos 3 instrumentos con **múltiples conceptos** (Posición + Recibido, Posición + Entregado, etc.)
- Al menos 3 registros con `currencyType = "EUR"` (para probar conversión)
- Al menos 1 registro con `currencyType = "JPY"`
- Mezcla de valores grandes y pequeños en `instrumentValue`
- Los cuatro conceptos posibles deben aparecer al menos una vez: `Posición`, `Recibido`, `Entregado`, `Corto`
- `instrumentType` siempre `"OperaciónRF"`

### Forwards (mínimo 12 registros)

Debe incluir:
- Mezcla de `forwardType`: `"TMPesoDolar"` y `"Divisa vs Divisa"`
- Mezcla de `settlement`: `"Liquidación Por Diferencia (Non Delivery)"` y `"Entregable (Delivery)"`
- Mezcla de `position`: `"Compra"` y `"Venta"`
- `nature` siempre derivada de `position`: Compra → `"Derecho"`, Venta → `"Obligación"`
- Para `TMPesoDolar`: `currency` siempre `"USD"`
- Para `Divisa vs Divisa`: incluir `"EUR"`, `"JPY"`, `"GBP"`

---

## Comportamiento de selección aleatoria

Cada llamada a un endpoint de reporte selecciona aleatoriamente entre **4 y 8 registros** de su matriz:

```csharp
var random = new Random();
int count = random.Next(4, 9);
var result = allItems.OrderBy(_ => random.Next()).Take(count).ToList();
```

Esto simula que diferentes rangos de fecha devuelven resultados distintos.

---

## Validación del token

En los endpoints de reporte, verificar que el header `Authorization` tenga formato `Bearer {token}` y que el token sea un JWT válido firmado con la misma clave usada en el login (`"eFinacMockSecretKey2026!"`). Si no es válido → 401.

---

## README.md

Debe incluir:

```markdown
# eFinac Mock API

Simula los endpoints de eFinac para pruebas de integración del RD#39191.

## Requisitos
- .NET 8 SDK

## Ejecutar
cd eFinacMockApi
dotnet run

Puerto: http://localhost:5200

## Endpoints

### POST /api/v1/Auth/login?targetService=Reporting
Body: { "username": "test", "password": "test", "externalSystemId": 4 }
Respuesta: { "success": true, "token": "..." }

### GET /api/v1/investmentreports/offshore-bonus
Headers: Authorization: Bearer {token}
Params: companyId=1&startDate=2026-01-01&endDate=2026-05-20

### GET /api/v1/investmentreports/forwards-divisas
Headers: Authorization: Bearer {token}
Params: companyId=1&startDate=2026-01-01&endDate=2026-05-20

## Notas
- Usuario y contraseña: cualquier valor no vacío funciona
- Los resultados son aleatorios (4-8 registros por llamada)
- El token expira en 24 horas
```

---

## Restricciones

- Todo en `Program.cs` y `MockData.cs` — sin capas adicionales
- Sin Entity Framework ni base de datos
- Sin pruebas unitarias
- `Microsoft.IdentityModel.Tokens` y `System.IdentityModel.Tokens.Jwt` para JWT (disponibles en NuGet)
- Verificar con `dotnet build` y `dotnet run` antes de entregar — debe levantar sin errores en `http://localhost:5200`
