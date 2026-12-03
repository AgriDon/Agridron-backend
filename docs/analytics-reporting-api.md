# Analytics & Reporting API

Documentación técnica de los endpoints del bounded context **Analytics & Reporting** (`AnalyticsReporting`).

- **Base URL:** `/api/v1`
- **Formato:** `application/json`
- **Errores:** RFC 7807 `ProblemDetails` con mensajes localizados (`en` por defecto, `es` vía `Accept-Language: es`)
- **Autenticación:** **Requerida** en todos los endpoints (`[Authorize]` — JWT Bearer):
  ```http
  Authorization: Bearer <token>
  ```
  Las solicitudes sin token válido retornan `401 Unauthorized`.

---

## Parámetros de filtro y paginación comunes

| Parámetro | Tipo | Descripción |
|---|---|---|
| `from` | `DateOnly` (`yyyy-MM-dd`, opcional) | Día UTC inicial inclusive. No puede ser posterior a `to`. |
| `to` | `DateOnly` (`yyyy-MM-dd`, opcional) | Día UTC final inclusive. |
| `status` | `string` (opcional) | Solo en reportes e historiales. Valores aceptados: `PLANNED`, `IN_PROGRESS`, `COMPLETED`, `CANCELLED`. |
| `farmId` | `long` (opcional) | Filtra por ID de finca. |
| `parcelId` | `long` (opcional) | Filtra por ID de parcela. |
| `page` | `int` (opcional) | Número de página (1-based). Cuando se usa paginación, la respuesta incluye el encabezado `X-Total-Count`. |
| `size` | `int` (opcional) | Tamaño de página. |

---

## 1. Mission Reports (`MissionReportsController`)

### `GET /api/v1/mission-reports`

Obtiene el reporte fitosanitario completo de cada misión, ordenado de la más reciente a la más antigua.

- **Query parameters:** `from`, `to`, `status`, `farmId`, `parcelId`, `page`, `size`
- **Encabezados de respuesta (si está paginado):** `X-Total-Count` (`int`)
- **Códigos de estado:** `200 OK`, `400 Bad Request`, `401 Unauthorized`

#### Ejemplo de respuesta (`200 OK`)

```json
[
  {
    "id": 12,
    "code": "M12-012",
    "missionId": 12,
    "farmId": 1,
    "parcelId": 3,
    "farmName": "Finca San Isidro",
    "parcelName": "Lote Norte",
    "crop": "Vid - Red Globe",
    "date": "2026-11-20T14:30:00+00:00",
    "status": "COMPLETED",
    "missionStatus": "COMPLETED",
    "area": 4.5,
    "operator": "Carlos Mendoza",
    "treatmentType": "Fumigación foliar",
    "product": "Azoxystrobin 25%",
    "dose": 1.8,
    "appliedVolume": 8.1,
    "progress": 100,
    "observations": "Cobertura completa sin viento cruzado.",
    "startedAt": "2026-11-20T14:30:00+00:00",
    "completedAt": "2026-11-20T15:33:00+00:00",
    "flightHours": 1.05
  }
]
```

---

### `GET /api/v1/mission-reports/{missionId}`

Obtiene el reporte técnico fitosanitario completo de una misión específica.

- **Path parameter:** `missionId` (`long`)
- **Códigos de estado:** `200 OK`, `401 Unauthorized`, `404 Not Found`

#### Ejemplo de respuesta (`200 OK`)

Retorna un objeto `MissionReportResource` con el mismo esquema descrito arriba.

---

## 2. Mission Histories (`MissionHistoriesController`)

### `GET /api/v1/mission-histories`

Obtiene una fila resumida por misión, ordenada de la más reciente a la más antigua.

- **Query parameters:** `from`, `to`, `status`, `farmId`, `parcelId`, `page`, `size`
- **Encabezados de respuesta (si está paginado):** `X-Total-Count` (`int`)
- **Códigos de estado:** `200 OK`, `400 Bad Request`, `401 Unauthorized`

#### Ejemplo de respuesta (`200 OK`)

```json
[
  {
    "id": 12,
    "code": "M12-012",
    "date": "2026-11-20T14:30:00+00:00",
    "status": "COMPLETED",
    "farmName": "Finca San Isidro",
    "parcelName": "Lote Norte",
    "crop": "Vid - Red Globe",
    "area": 4.5,
    "operator": "Carlos Mendoza",
    "progress": 100
  }
]
```

---

## 3. Operational Metrics (`OperationalMetricsController`)

### `GET /api/v1/operational-metrics`

Obtiene conteos de misiones por estado, hectáreas tratadas, horas de vuelo y consumo real de insumos agroquímicos (`supplyUsage`).

- **Query parameters:** `from`, `to`, `farmId`, `parcelId`
- **Códigos de estado:** `200 OK`, `400 Bad Request`, `401 Unauthorized`

#### Ejemplo de respuesta (`200 OK`)

```json
{
  "totalMissions": 10,
  "plannedMissions": 2,
  "inProgressMissions": 1,
  "completedMissions": 6,
  "cancelledMissions": 1,
  "treatedHectares": 28.5,
  "totalFlightHours": 12.8,
  "supplyUsage": [
    {
      "id": 4,
      "name": "Glifosato 48%",
      "type": "herbicide",
      "appliedTotal": 42.5,
      "stockLiters": 180.0,
      "minimumStockLiters": 40.0,
      "expirationDate": "2027-06-30",
      "isLowStock": false
    }
  ]
}
```

---

## 4. Performance Indicators (`PerformanceIndicatorsController`)

### `GET /api/v1/performance-indicators`

Obtiene métricas de eficiencia y ahorros estimados respecto a pulverización tradicional sobre las misiones completadas. Cuando no existen misiones completadas en el rango filtrado, los valores retornados son `0`.

- **Query parameters:** `from`, `to`, `farmId`, `parcelId`
- **Códigos de estado:** `200 OK`, `400 Bad Request`, `401 Unauthorized`

#### Supuestos base de negocio (`SavingsBaseline`)

| Indicador | Valor base configurado |
|---|---|
| Reducción estimada de agua | `90%` (`180 L` ahorrados por hectárea tratada) |
| Reducción estimada de agroquímicos | `30%` (`0.8 L` ahorrados por hectárea tratada) |
| Ahorro económico estimado | `$42 USD` por hectárea tratada |

#### Ejemplo de respuesta (`200 OK`)

```json
{
  "treatedHectares": 28.5,
  "totalFlightHours": 12.8,
  "waterSavedLiters": 5130.0,
  "waterSavingsPercent": 90.0,
  "chemicalSavedLiters": 22.8,
  "chemicalSavingsPercent": 30.0,
  "costSavedUsd": 1197.0,
  "averageTimePerHectareMin": 26.95,
  "completedMissionsCount": 6
}
```

---

## Catálogo de errores (`AnalyticsReportingErrors`)

| Código | HTTP | Descripción |
|---|---|---|
| `InvalidReportDateRange` | `400 Bad Request` | La fecha `from` es posterior a la fecha `to`. |
| `InvalidReportStatusFilter` | `400 Bad Request` | Valor de `status` inválido (usar `PLANNED`, `IN_PROGRESS`, `COMPLETED` o `CANCELLED`). |
| `MissionReportNotFound` | `404 Not Found` | No existe un reporte para el `missionId` especificado. |
