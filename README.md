# AgriDron Backend

Backend de **AgriDron Solutions**: monolito modular construido con **C# 14**, **ASP.NET Core 10**
y **MySQL 8**. Implementa DDD táctico y CQRS ligero por *bounded context*.

Este repositorio contiene el **shared kernel** (base técnica común) sobre el que se implementan
los seis bounded contexts del producto.

## Stack

| Elemento | Versión / decisión |
|---|---|
| .NET | 10 (SDK 10.0.403) |
| Lenguaje | C# 14 |
| Framework web | ASP.NET Core 10 (controladores) |
| Persistencia | Entity Framework Core 10 |
| Proveedor de base de datos | `MySql.EntityFrameworkCore` 10 |
| Base de datos | MySQL 8 (columna espacial nativa `GEOMETRY`) |
| Migraciones | EF Core Migrations |
| Mediador | Cortex.Mediator |
| Documentación API | Swashbuckle / OpenAPI 3 |
| Pruebas | xUnit, FluentAssertions, MySQL real |
| Arquitectura | Monolito modular + DDD por capas + CQRS ligero |

## Requisitos

- .NET SDK 10 (`dotnet --version` debe reportar `10.0.x`)
- Docker y Docker Compose
- (Opcional) `dotnet-ef` como herramienta global: `dotnet tool install --global dotnet-ef`

## Inicio rápido

```bash
cp .env.example .env

# Base de datos MySQL
docker compose up -d mysql

# Restaurar dependencias
dotnet restore Agridron.Backend.slnx

# Aplicar migraciones (la API también las aplica al arrancar)
dotnet ef database update --project Agridron.Backend.API

# Aplicación
dotnet run --project Agridron.Backend.API
```

La API queda disponible en `http://localhost:5000`.

| Recurso | URL |
|---|---|
| Swagger UI (local) | `http://localhost:5000/swagger` |
| OpenAPI JSON (local) | `http://localhost:5000/swagger/v1/swagger.json` |
| API (prefijo versionado) | `http://localhost:5000/api/v1` |
| Producción (Render) | `https://agridron-backend.onrender.com/swagger` |

## Variables de entorno en producción

Para el despliegue en Render (`Agridron.Backend.API`), se configuran:

- `ConnectionStrings__DefaultConnection`: cadena de conexión a MySQL 8
- `JWT_SECRET`: clave HMAC-SHA256 mínima de 32 caracteres para firmar tokens JWT
- `Brevo__Enabled`: `true` / `false` para envío transaccional de verificación de correo
- `BREVO_API_KEY`: clave API de Brevo
- `Brevo__SenderEmail`: correo remitente verificado en Brevo
- `Brevo__FrontendBaseUrl`: URL base del frontend (`https://agridron-frontend.onrender.com`)

## Estructura

```text
Agridron.Backend.API
├── Program.cs                         # composición, JWT Bearer, Swagger, Brevo HTTP client y migraciones
├── FieldManagement/                   # fincas, parcelas, cultivos y áreas de fumigación
│   ├── Domain/                        # agregados, value objects, eventos, repositorios
│   ├── Application/                   # command/query services
│   ├── Infrastructure/Persistence/    # configuraciones EF Core y repositorios
│   └── Interfaces/Rest/               # controladores, resources y assemblers
├── IAM/                               # usuarios, roles, JWT, hashing BCrypt y verificación vía Brevo
├── FlightOperations/                  # misiones, drones, incidentes, telemetría y mantenimiento
├── WeatherIntegration/                # registros climáticos, alertas y políticas de aspersión
├── AnalyticsReporting/                # reportes de misión, historiales, métricas operativas e indicadores
├── InventoryAndResourceManagement/    # insumos químicos y boquillas de aspersión
├── Infrastructure/                    # DbContext, migraciones EF Core y seeding inicial
└── Shared/                            # shared kernel
    ├── Application/Model              # Result<T> y utilidades de aplicación
    ├── Domain/Model                   # Entity, AggregateRoot, ValueObject, Error
    ├── Domain/Repositories            # IBaseRepository, IUnitOfWork
    ├── Infrastructure/Persistence     # AppDbContext, base repository, interceptor de auditoría
    ├── Infrastructure/Pipeline        # middleware global de excepciones
    ├── Interfaces/Rest                # Problem Details (RFC 7807)
    └── Resources                      # mensajes i18n (en/es)
```

Cada bounded context replica las capas `Domain`, `Application`, `Infrastructure` e `Interfaces`.
La regla de dependencia apunta siempre hacia el dominio: `Interfaces → Application → Domain`.

## Bounded contexts

| Bounded context | Tipo | Estado |
|---|---|---|
| Shared kernel | — | ✅ Implementado |
| Field Management | Supporting | ✅ Implementado |
| Identity & Access Management (`IAM`) | Generic | ✅ Implementado |
| Flight Operations | Core | ✅ Implementado |
| Weather Integration | Supporting | ✅ Implementado |
| Analytics & Reporting | Supporting | ✅ Implementado |
| Inventory & Resource Management | Supporting | ✅ Implementado |

## Pruebas

```bash
dotnet test Agridron.Backend.slnx
```

Las pruebas de integración usan un servidor MySQL 8 real (el mismo de
`docker compose up -d mysql`) contra la base `agridron_test_db`. Si no hay un servidor
accesible, esas pruebas se omiten automáticamente. Para apuntar a otro servidor:

```bash
export AGRIDRON_TEST_CONNECTION="server=localhost;port=3306;user=root;password=root;database=agridron_test_db"
```

## Convenciones

Antes de escribir código en un bounded context, lee
[`docs/backend-conventions.md`](docs/backend-conventions.md).

Decisiones de arquitectura registradas en [`docs/adrs`](docs/adrs) (incluye [`0004-jwt-bcrypt-and-brevo-for-iam.md`](docs/adrs/0004-jwt-bcrypt-and-brevo-for-iam.md)).

Documentación técnica por bounded context:
- Identity & Access Management (IAM): [`docs/iam-api.md`](docs/iam-api.md)
- Field Management: [`docs/field-persistence.md`](docs/field-persistence.md), [`docs/field-api.md`](docs/field-api.md) y [`docs/field-events.md`](docs/field-events.md)
- Flight Operations: [`docs/flight-operations-api.md`](docs/flight-operations-api.md)
- Analytics & Reporting: [`docs/analytics-reporting-api.md`](docs/analytics-reporting-api.md)
- Inventory & Resource Management: [`docs/inventory-and-resource-management-api.md`](docs/inventory-and-resource-management-api.md)
- Weather Integration: [`docs/weather-integration-api.md`](docs/weather-integration-api.md)

## Ramas

- `main`: versiones liberadas.
- `develop`: integración.
- `feature/<bc>-<descripcion>`: trabajo por bounded context.
- `hotfix/<descripcion>`: correcciones urgentes.

Los commits siguen [Conventional Commits](https://www.conventionalcommits.org/).
