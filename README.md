# QuoteHub

Monorepo de QuoteHub.

| Carpeta     | Stack                            |
|-------------|----------------------------------|
| `backend/`  | .NET 10, ASP.NET Core (controllers), EF Core + PostgreSQL, Keycloak |
| `frontend/` | React 19, TypeScript, Vite, Tailwind CSS, TanStack Query|

## Backend

Clean Architecture con Vertical Slices dentro de la capa de aplicación: cada caso de uso
(`CreateTenant`, `CreateQuote`, `RegisterPayment`, …) vive en su propia carpeta con su command/query,
handler, DTOs y validador.

```
backend/
├── QuoteHub.sln
├── Directory.Build.props        # TargetFramework, Nullable, warnings como errores
├── global.json                  # SDK fijado
├── Dockerfile                   # Imagen de producción de la Api
├── src/
│   ├── QuoteHub.Api/            # Controllers/, Configurations/, Middlewares/, Filters/ (OpenAPI), Policies/
│   ├── QuoteHub.Infrastructure/ # Persistence/ (EF Core, Repositories), Security/ (cifrado), Identity/ (Keycloak), HealthChecks/
│   ├── QuoteHub.Application/    # Features/<Entidad>/<CasoDeUso>/, Abstractions/Messaging (ISender), Behaviours/, Interfaces/ (puertos)
│   └── QuoteHub.Domain/         # Entities/, Enums/, Exceptions/, Messages/ — sin dependencias
└── tests/
    ├── QuoteHub.Domain.Tests/
    ├── QuoteHub.Application.Tests/
    ├── QuoteHub.Infrastructure.Tests/
    └── QuoteHub.Api.Tests/      # Pipeline HTTP completo con WebApplicationFactory
```

Dirección de dependencias:

```
Api ──► Application ◄── Infrastructure
 │                          ▲
 └──────────────────────────┘
Application ──► Domain (no depende de nada)
```

### Infra local (PostgreSQL + Keycloak)

```bash
cp .env.example .env            # y cambia los valores change-me
docker compose up -d            # Postgres en :5432, Keycloak en :8080 con el realm quotehub importado
```

### Base de datos (scripts SQL)

El esquema no lo crea EF: vive en `database/ddl/` como scripts SQL idempotentes que se ejecutan en orden.

| Archivo | Contenido |
|---|---|
| `010_tenants.sql`, `020_users.sql`, … (`0xx`) | Tablas (solo columnas), una por archivo |
| `900_constraints.sql` | PK, FK y CHECK |
| `910_indexes.sql` | Índices, incluidos los únicos |
| `920_comments.sql` | `COMMENT ON COLUMN` |

Docker los ejecuta solo la primera vez que se crea el volumen de Postgres. Para aplicarlos a mano (o tras un cambio):

```bash
for f in database/ddl/*.sql; do docker compose exec -T postgres psql -v ON_ERROR_STOP=1 -U quotehub -d quotehub < "$f"; done
```

Una tabla nueva es un `0xx_<tabla>.sql`; sus constraints, índices y comentarios se agregan (idempotentes) en los `9xx`,
que corren después de todas las tablas. Todo cambio de SQL va acompañado del cambio en la configuración de EF: `DatabaseScriptsTests` falla si una columna o índice único del modelo no está en los scripts.

El realm (`infra/keycloak/quotehub-realm.json`) trae los roles `super_admin`, `admin`, `supervisor` y `vendedor`,
el client público `quotehub-web` (emite `roles`, `tenant_id` y la audiencia `quotehub-api`), el client confidencial
`quotehub-backend` cuyo service account administra usuarios, y el usuario `superadmin`. Las contraseñas y el secret
salen de `.env`. El import solo corre si el realm no existe: si cambias el JSON, recrea el contenedor de Keycloak.

Secretos de la Api (user-secrets, nunca en `appsettings`):

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:QuoteHub" "Host=localhost;Port=5432;Database=quotehub;Username=quotehub;Password=<POSTGRES_PASSWORD>" --project src/QuoteHub.Api
dotnet user-secrets set "Keycloak:AdminClientSecret" "<QUOTEHUB_BACKEND_CLIENT_SECRET>" --project src/QuoteHub.Api
dotnet user-secrets set "Encryption:Keys:v1" "$(openssl rand -base64 32)" --project src/QuoteHub.Api
dotnet user-secrets set "Encryption:LookupHashKey" "$(openssl rand -base64 32)" --project src/QuoteHub.Api
```

```bash
cd backend
dotnet build
dotnet test
dotnet run --project src/QuoteHub.Api
```

En Development la Api expone Swagger UI en http://localhost:5291/swagger (documento en `/openapi/v1.json`).
Para autenticarte, pega en **Authorize** un access token del realm `quotehub` (client `quotehub-web`).

### Convenciones de la Api

- **Controllers sin lógica**: cada acción solo despacha con `Sender.Send(command)`. La validación (FluentValidation en
  el `ValidationBehaviour`), la autorización (atributos) y la traducción de errores (`ApiExceptionHandler`) están
  centralizadas.
- **Casos de uso** en `Application/Features/<Entidad>/<CasoDeUso>/{Commands, Dtos, Validators}`, despachados por un
  `ISender` propio (mismo uso que MediatR, sin licencia comercial).
- **JSON en snake_case** de punta a punta, incluidos los nombres de campo en los errores de validación.
- **Respuesta exitosa**: `{ "message": "...", "results": { ... } }`.
- **Errores**: ProblemDetails con `code` estable, `trace_id` y `correlation_id`. Los esperados se lanzan como
  excepciones del dominio (`ValidationException`, `ConflictException`). Para agregar una nueva,
  crea la clase en `Domain/Exceptions` y su status en `Api/Middlewares/ExceptionStatusCodes.cs`; un test falla si falta.
  Cualquier otra excepción responde 500 genérico y se registra en el log.
- **`X-Correlation-ID`**: se reutiliza el que llega o se genera uno; vuelve en la respuesta y acompaña cada línea de log.
- **Health checks**: `/health/live` (proceso vivo) y `/health/ready` (Postgres y Keycloak).
- **Datos sensibles cifrados**: `document_number` (tenants y users) y `rut` se guardan con AES-256-GCM
  (`Infrastructure/Security/SensitiveDataProtector`) mediante un value converter de EF; el resto del código ve el valor
  en claro. Como ese cifrado no sirve para buscar, la unicidad y la búsqueda del documento del tenant usan
  `document_hash` (HMAC-SHA256). Keycloak solo recibe correo, nombre y `tenant_id`; nunca la cédula.

### Crear un tenant (HU-00)

`POST /api/admin/tenants`, exclusivo del rol `super_admin`. Crea el tenant, crea su admin inicial en Keycloak (con
contraseña temporal y `UPDATE_PASSWORD`) y lo guarda en `users`. Si falla la escritura en la base, el usuario de
Keycloak se elimina como compensación.

```json
{
  "person_type": "juridica",
  "display_name": "Acme",
  "legal_name": "Acme S.A.S.",
  "document_type": "NIT",
  "document_number": "800197268",
  "verification_digit": 4,
  "rut": "800197268-4",
  "require_approval_for_pdf": true,
  "admin": { "document_number": "79111222", "full_name": "Carlos Gómez", "email": "carlos@acme.co", "temporary_password": "Temporal123*" }
}
```

Para `natural`: `document_type` es `CC` y no se envían `legal_name` ni `verification_digit`. Si se omiten
`admin.document_number` y `admin.full_name`, se toman del tenant. Respuestas: `201`, `400` (validación o regla de
negocio), `409` (documento o correo ya existen), `401`/`403` sin token o sin el rol.

### Producción

Imagen: `docker build -t quotehub-api backend/` (corre como usuario no root, escucha en `8080`).

Variables obligatorias (nunca en `appsettings`):

| Variable | Ejemplo |
|---|---|
| `ConnectionStrings__QuoteHub` | `Host=...;Database=quotehub;Username=...;Password=...;SSL Mode=Require` |
| `Keycloak__BaseUrl` | `https://auth.tudominio.com` (debe ser https; la Api no arranca si no) |
| `Keycloak__AdminClientSecret` | secret del client `quotehub-backend` |
| `Cors__AllowedOrigins__0` | `https://app.tudominio.com` |
| `Encryption__Keys__v1` | 32 bytes aleatorios en base64 (`openssl rand -base64 32`) |
| `Encryption__LookupHashKey` | 32 bytes aleatorios en base64, distintos de la llave de cifrado |

Las llaves de cifrado van en el gestor de secretos y **no se pueden perder**: sin ellas, los documentos guardados son
ilegibles. Para rotar, agrega `Encryption__Keys__v2` y cambia `Encryption__ActiveKeyId=v2`, conservando `v1` para leer
lo anterior. `LookupHashKey` no se rota sin recalcular `document_hash` de todos los tenants.

Opcionales: `Swagger__Enabled=true` para exponer Swagger (apagado por defecto). Los logs salen en JSON con el
`CorrelationId` en cada línea.

Base de datos: ejecuta los scripts de `database/ddl/` en orden desde el pipeline de despliegue (son idempotentes);
la Api nunca crea ni modifica tablas.

Probes: liveness `GET /health/live`, readiness `GET /health/ready`.

## Frontend

Feature-Sliced Design. Una capa solo puede importar de las capas que están debajo:
`app → pages → features → entities → shared`. `shared` no contiene lógica de negocio.

```
frontend/src/
├── app/       # routes/, providers/ (Auth, Tenant, Query), styles/global.css, App.tsx
├── pages/     # QuotesPage, QuoteDetailPage, UsersPage, QuoteTypesPage
├── features/  # create-quote, register-payment, approve-quote, download-quote-pdf
├── entities/  # quote, payment, user, quote-type (tipos + queries)
└── shared/    # ui/, api/, lib/
```

Imports absolutos con `@/` (por ejemplo `@/shared/ui/Button`).

```bash
cd frontend
npm install
npm run dev
```
