# QuoteHub

Monorepo de QuoteHub.

| Carpeta     | Stack                            |
|-------------|----------------------------------|
| `backend/`  | .NET 10, ASP.NET Core Minimal APIs |
| `frontend/` | React 19, TypeScript, Vite, Tailwind CSS, TanStack Query|

## Backend

Clean Architecture con Vertical Slices dentro de la capa de aplicación: cada caso de uso
(`CreateQuote`, `RegisterPayment`, `ApproveQuote`, `DownloadQuotePdf`) vive en su propia carpeta
con su command/query, handler y validador.

```
backend/
├── QuoteHub.sln
├── Directory.Build.props        # TargetFramework, Nullable, warnings como errores
├── global.json                  # SDK fijado
├── src/
│   ├── QuoteHub.Api/            # Presentación: Endpoints/, Middleware/, Program.cs
│   ├── QuoteHub.Infrastructure/ # Persistence/ (EF Core, Migrations, Repositories), Storage/, Pdf/
│   ├── QuoteHub.Application/    # Quotes/<Slice>/, Interfaces/ (puertos)
│   └── QuoteHub.Domain/         # Quotes/, Users/, Common/ — sin dependencias
└── tests/
    └── QuoteHub.Domain.Tests/
```

Dirección de dependencias:

```
Api ──► Application ◄── Infrastructure
 │                          ▲
 └──────────────────────────┘
Application ──► Domain (no depende de nada)
```

```bash
cd backend
dotnet build
dotnet test
dotnet run --project src/QuoteHub.Api
```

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
