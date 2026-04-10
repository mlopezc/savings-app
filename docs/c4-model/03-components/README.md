# C4 Level 3 — Components

> Generated: 2026-04-09

Este directorio contiene los diagramas de componentes (C4 Level 3) para los contenedores principales de SavingsApp.

## Archivos

| Archivo | Contenedor | Tecnologia |
|---|---|---|
| [`backend.md`](./backend.md) | `SavingsApp.Api` — REST API | ASP.NET Core 9 / Minimal APIs / EF Core 9 |
| [`frontend.md`](./frontend.md) | `SavingsApp.Web` — Web Application | Next.js 15 / React 19 / TypeScript 5.7 |

## Componentes por contenedor

### Backend (`SavingsApp.Api`) — 9 componentes

```
Bootstrap (Program.cs)
├── JWT Bearer Middleware
├── AuthEndpoints        → AuthService        → AppDbContext → SQLite
├── AccountEndpoints     → AccountService     → AppDbContext
└── TransactionEndpoints → TransactionService → AppDbContext
                                    ↑
                           JwtConfiguration (solo AuthService)
                           DTOs (contratos entrada/salida)
                           Domain Models (User, Account, Transaction)
```

### Frontend (`SavingsApp.Web`) — 11 componentes

```
RootLayout
├── HomePage             → redirect /dashboard
├── LoginPage            → API Client → Auth Store
├── RegisterPage         → API Client → Auth Store
├── DashboardPage        → API Client, Auth Store, AccountCard
└── AccountDetailPage    → API Client, Auth Store
                           DepositWithdrawForm → API Client
                           TransactionList

API Client (lib/api.ts)  → Auth Store (getToken)
                         → REST API (fetch HTTP)
Auth Store (lib/auth.ts) → localStorage
```

## Navegacion del modelo C4

| Nivel | Archivo |
|---|---|
| L1 — Context | [`../01-context.md`](../01-context.md) |
| L2 — Container | [`../02-container.md`](../02-container.md) |
| L3 — Components (Backend) | [`./backend.md`](./backend.md) |
| L3 — Components (Frontend) | [`./frontend.md`](./frontend.md) |
