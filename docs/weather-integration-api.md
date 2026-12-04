# Weather Integration API

Documentación técnica de los endpoints del bounded context **Weather Integration** (`WeatherIntegration`).

- **Base URL:** `/api/v1`
- **Formato:** `application/json`
- **Errores:** RFC 7807 `ProblemDetails` con mensajes localizados (`en` por defecto, `es` vía `Accept-Language: es`)
- **Autenticación:** **Requerida** en todos los endpoints (`[Authorize]` — JWT Bearer):
  ```http
  Authorization: Bearer <token>
  ```
  Las solicitudes sin token válido retornan `401 Unauthorized`.

---

## Endpoints (`WeatherRecordsController`)

### 1. `GET /api/v1/weather-records`

Lista los registros climáticos guardados al iniciar misiones de fumigación, ordenados del más reciente al más antiguo. Permite filtrar por rango de fechas de guardado, nivel de alerta y paginación.

#### Parámetros de consulta

| Parámetro | Tipo | Descripción |
|---|---|---|
| `from` | `DateTimeOffset` (opcional) | Solo registros guardados en o después de este instante. No puede ser posterior a `to`. |
| `to` | `DateTimeOffset` (opcional) | Solo registros guardados en o antes de este instante. |
| `alertLevel` | `string` (opcional) | Filtra por nivel de alerta general: `Favorable`, `Medium` o `High`. |
| `page` | `int` (opcional) | Índice de página (0-based). Si se especifica paginación, la respuesta incluye el encabezado `X-Total-Count`. |
| `size` | `int` (opcional) | Tamaño de página. |

- **Códigos de estado:** `200 OK`, `400 Bad Request`, `401 Unauthorized`

#### Ejemplo de respuesta (`200 OK`)

```json
[
  {
    "id": 1,
    "missionId": 12,
    "missionCode": "MIS-2026-012",
    "parcelId": 3,
    "parcelName": "Lote Norte",
    "latitude": -14.0678,
    "longitude": -75.7286,
    "temperature": 24.5,
    "humidity": 62,
    "windSpeed": 11.4,
    "precipitation": 0.0,
    "precipitationProbability": 15,
    "observedAt": "2026-12-03T14:25:00+00:00",
    "recordedAt": "2026-12-03T14:30:00+00:00",
    "alertLevel": "MEDIUM",
    "alerts": [
      {
        "severity": "MEDIUM",
        "message": "weather.alert.moderateWind"
      }
    ]
  }
]
```

---

### 2. `GET /api/v1/weather-records/{id}`

Obtiene el detalle de un registro climático por su identificador único.

- **Path parameter:** `id` (`long`)
- **Códigos de estado:** `200 OK`, `401 Unauthorized`, `404 Not Found`

---

### 3. `POST /api/v1/weather-records`

Guarda la medición meteorológica obtenida por el frontend para el centro de la parcela al iniciar la misión. El backend evalúa automáticamente las alertas (`alerts`) y determina el nivel general (`alertLevel`) aplicando `SprayingWeatherPolicy`. Cada misión admite como máximo un registro climático.

- **Códigos de estado:** `201 Created` (con cabecera `Location`), `400 Bad Request`, `401 Unauthorized`, `409 Conflict`

#### Ejemplo de solicitud (`CreateWeatherRecordResource`)

```json
{
  "missionId": 12,
  "missionCode": "MIS-2026-012",
  "parcelId": 3,
  "parcelName": "Lote Norte",
  "latitude": -14.0678,
  "longitude": -75.7286,
  "temperature": 24.5,
  "humidity": 62,
  "windSpeed": 11.4,
  "precipitation": 0.0,
  "precipitationProbability": 15,
  "observedAt": "2026-12-03T14:25:00+00:00"
}
```

#### Ejemplo de respuesta (`201 Created`)

Retorna el objeto `WeatherRecordResource` creado junto con la cabecera `Location: /api/v1/weather-records/{id}`.

---

## Reglas de Evaluación Climática (`SprayingWeatherPolicy`)

| Condición evaluada | Umbral | Severidad | Clave i18n generada |
|---|---|---|---|
| Viento fuerte | `windSpeed > 15 km/h` | `HIGH` | `weather.alert.wind` |
| Lluvia activa | `precipitation > 0 mm` | `HIGH` | `weather.alert.rain` |
| Viento moderado | `10 < windSpeed <= 15 km/h` | `MEDIUM` | `weather.alert.moderateWind` |
| Calor elevado | `temperature > 30 °C` | `MEDIUM` | `weather.alert.heat` |
| Lluvia probable | `precipitationProbability >= 70%` | `MEDIUM` | `weather.alert.rainLikely` |
| Viento muy calmo | `windSpeed < 3 km/h` | `LOW` | `weather.alert.calmWind` |
| Lluvia posible | `40% <= precipitationProbability < 70%` | `LOW` | `weather.alert.rainPossible` |
| Baja humedad relativa | `humidity < 50%` | `LOW` | `weather.alert.lowHumidity` |

> Las alertas `LOW` son solo informativas: un registro con únicamente alertas `LOW` conserva nivel general `FAVORABLE`.

---

## Catálogo de errores (`WeatherIntegrationErrors`)

| Código | HTTP | Descripción |
|---|---|---|
| `MissionIdInvalid` | `400 Bad Request` | `missionId` debe ser mayor a `0`. |
| `MissionCodeRequired` | `400 Bad Request` | `missionCode` es obligatorio. |
| `MissionCodeTooLong` | `400 Bad Request` | `missionCode` excede `50` caracteres. |
| `ParcelIdInvalid` | `400 Bad Request` | `parcelId` debe ser mayor a `0`. |
| `ParcelNameRequired` | `400 Bad Request` | `parcelName` es obligatorio. |
| `ParcelNameTooLong` | `400 Bad Request` | `parcelName` excede `120` caracteres. |
| `LatitudeOutOfRange` | `400 Bad Request` | `latitude` debe estar entre `-90` y `90`. |
| `LongitudeOutOfRange` | `400 Bad Request` | `longitude` debe estar entre `-180` y `180`. |
| `HumidityOutOfRange` | `400 Bad Request` | `humidity` debe estar entre `0` y `100`. |
| `WindSpeedNegative` | `400 Bad Request` | `windSpeed` no puede ser negativa. |
| `PrecipitationNegative` | `400 Bad Request` | `precipitation` no puede ser negativa. |
| `PrecipitationProbabilityOutOfRange` | `400 Bad Request` | `precipitationProbability` debe estar entre `0` y `100`. |
| `DateRangeInvalid` | `400 Bad Request` | `from` es posterior a `to`. |
| `WeatherRecordNotFound` | `404 Not Found` | No existe registro climático para el `id` indicado. |
| `WeatherRecordAlreadyExists` | `409 Conflict` | La misión indicada ya cuenta con un registro climático. |
