# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Propósito

Mock API para el RD#39191. Simula los endpoints de eFinac para que FinacFx pueda probar el flujo completo de autenticación y reportes de inversión sin depender del servidor real.

## Commands

```bash
dotnet build
dotnet run          # levanta en http://localhost:5200
```

### Docker
```bash
docker build -t efinacmockapi .
docker run -p 8080:8080 efinacmockapi
```

### Swagger UI
Disponible en `http://localhost:5200/swagger` (siempre activo, no solo en Development).

## Architecture

ASP.NET Core 8.0 **Minimal API** — sin controllers, sin capas. Toda la lógica de endpoints vive en `Program.cs`.

- **Program.cs**: Entrada de la aplicación y definición de los 3 endpoints. Incluye generación y validación de JWT, y la función `ValidateReportParams` compartida por los dos endpoints de reporte.
- **MockData.cs**: Matrices estáticas de datos (`Bonos` y `Forwards`). Cada llamada a un endpoint de reporte selecciona aleatoriamente entre 4 y 8 registros (`random.Next(4, 9)`).
- **Dockerfile**: Multi-stage build (`sdk:8.0` → `aspnet:8.0`). Expone puertos 8080 (HTTP) y 8081 (HTTPS).

## Endpoints

| Método | Ruta | Auth |
|--------|------|------|
| POST | `/api/v1/Auth/login` | No |
| GET | `/api/v1/investmentreports/offshore-bonus` | Bearer JWT |
| GET | `/api/v1/investmentreports/forwards-divisas` | Bearer JWT |

## JWT

- Clave de firma: `"eFinacMockSecretKey2026!"` (estática, definida en `Program.cs`)
- Algoritmo: HMAC-SHA256
- Expiración: 24 horas
- Login exitoso: cualquier `username` y `password` no vacíos

## Validaciones de los endpoints de reporte (400)

- `companyId` ausente o ≤ 0
- `startDate` o `endDate` ausentes o con formato inválido (`yyyy-MM-dd`)
- `endDate` es fecha futura
- `endDate` anterior a `startDate`

## Agregar nuevos endpoints

Agregar directamente en `Program.cs` con `app.MapGet/MapPost`. Si el endpoint requiere datos mock, agregar la matriz en `MockData.cs`.
