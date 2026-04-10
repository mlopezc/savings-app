# Tech Stack Overview — SavingsApp

> Generated: 2026-04-09  
> Branch: `documentacion`  
> Evidence source: source files, `.csproj`, `package.json`, `tsconfig.json`, `tailwind.config.ts`, `Program.cs`, `AppDbContext.cs`

---

## 1. Resumen Ejecutivo

SavingsApp es una aplicacion web full-stack de gestion de finanzas personales organizada como **monorepo con dos proyectos independientes**:

| Proyecto | Tecnologia principal | Puerto |
|---|---|---|
| `SavingsApp.Api` | ASP.NET Core 9 — Minimal APIs | `5000` |
| `SavingsApp.Web` | Next.js 15 + React 19 + TypeScript | `3000` |

La comunicacion entre ambas capas es via **HTTP/REST con JWT Bearer tokens**. La persistencia se resuelve con **SQLite** embebido, gestionado mediante **Entity Framework Core 9**. No existe infraestructura de contenedores, CI/CD ni entorno de produccion definido en el repositorio.

---

## 2. Tabla de Tecnologias por Categoria

### Backend

| Tecnologia | Version | Evidencia directa |
|---|---|---|
| .NET / ASP.NET Core | **9.0** | `<TargetFramework>net9.0</TargetFramework>` — `SavingsApp.Api.csproj` |
| C# | **13** (inferido de .NET 9) | Uso de primary constructors, collection expressions `[]` — `AppDbContext.cs`, `AuthService.cs` |
| ASP.NET Core Minimal APIs | **9.0** | `app.MapGet`, `app.MapPost`, extension methods en `Endpoints/` — `Program.cs` |
| Entity Framework Core | **9.0.0** | `Microsoft.EntityFrameworkCore.Sqlite` v9.0.0 — `.csproj` |
| Microsoft.AspNetCore.Authentication.JwtBearer | **9.0.0** | PackageReference — `.csproj` |
| BCrypt.Net-Next | **4.0.3** | PackageReference — `.csproj`; `BCrypt.Net.BCrypt.HashPassword` — `AuthService.cs` |
| SQLite | **UNKNOWN** (embebido en EF Core 9) | `options.UseSqlite(...)` — `Program.cs`; archivo `savingsapp.db` presente en repo |

### Frontend

| Tecnologia | Version | Evidencia directa |
|---|---|---|
| Next.js | **^15.0.0** | `"next": "^15.0.0"` — `package.json` |
| React | **^19.0.0** | `"react": "^19.0.0"` — `package.json` |
| React DOM | **^19.0.0** | `"react-dom": "^19.0.0"` — `package.json` |
| TypeScript | **^5.7.2** | `"typescript": "^5.7.2"` — `package.json` |
| Tailwind CSS | **^3.4.17** | `"tailwindcss": "^3.4.17"` — `package.json`; `tailwind.config.ts` |
| PostCSS | **^8.4.49** | `"postcss": "^8.4.49"` — `package.json`; `postcss.config.js` |
| Autoprefixer | **^10.4.20** | `"autoprefixer": "^10.4.20"` — `package.json` |
| Node.js | **~22** (Assumption) | `"@types/node": "^22.10.1"` — `package.json` |

### Base de Datos

| Tecnologia | Version | Evidencia directa |
|---|---|---|
| SQLite | **UNKNOWN** | Archivo `savingsapp.db`; `UseSqlite(...)` en `Program.cs` |
| EF Core ORM | **9.0.0** | `Microsoft.EntityFrameworkCore.Sqlite` v9.0.0 — `.csproj` |

### Seguridad / Auth

| Tecnologia | Version | Evidencia directa |
|---|---|---|
| JWT (HS256) | **UNKNOWN** (spec) | `SecurityAlgorithms.HmacSha256` — `AuthService.cs`; `JwtSecurityToken` con `expires: +8h` |
| BCrypt | **4.0.3** | `BCrypt.Net.BCrypt.HashPassword / Verify` — `AuthService.cs` |
| CORS | Built-in ASP.NET Core 9 | `builder.Services.AddCors(...)`, `WithOrigins(...)` — `Program.cs` |

### Testing

| Categoria | Estado |
|---|---|
| Framework de tests unitarios | **Not found** — no existe ninguna referencia en `.csproj` ni `package.json` |
| Tests de integracion | **Not found** |
| Linting (frontend) | `next lint` en scripts — configuracion efectiva **Not found** (no `.eslintrc`) |

### DevOps / Infraestructura

| Categoria | Estado |
|---|---|
| Docker / docker-compose | **Not found** |
| CI/CD (GitHub Actions, etc.) | **Not found** |
| Variables de entorno de produccion | **Not found** — solo documentadas en `README.md` |
| Gestion de migraciones EF Core | **Not used** — se usa `EnsureCreatedAsync()` en lugar de `MigrateAsync()` — `Program.cs:63` |

---

## 3. Justificacion Tecnica Basada en Evidencia

### ASP.NET Core 9 — Minimal APIs
**Evidencia:** `Program.cs` usa exclusivamente `app.MapGet / MapPost` y extension methods en `Endpoints/`. No hay controladores (`[ApiController]`, `ControllerBase`).  
**Justificacion inferida:** Las Minimal APIs reducen el boilerplate frente a los controladores MVC tradicionales, apropiado para una API CRUD con pocos dominios.

### Entity Framework Core 9 + SQLite
**Evidencia:** `AppDbContext.cs` hereda de `DbContext`; `OnModelCreating` define indices, constraints y relaciones cascade. El archivo `savingsapp.db` esta en el repositorio (no ignorado en `.gitignore` segun el listado — Assumption: forma parte del dev setup).  
**Justificacion inferida:** SQLite elimina la necesidad de un servidor de base de datos externo para desarrollo local. `EnsureCreatedAsync` (en lugar de migraciones) indica que la base de datos se recrea desde el schema en cada entorno nuevo.

### JWT Bearer (HS256) + BCrypt
**Evidencia:** `JwtConfiguration.cs` valida que la clave tenga al menos 32 bytes; los tokens expiran en 8 horas (`AuthService.cs`). Las contrasenas nunca se persisten en texto plano.  
**Justificacion inferida:** Autenticacion stateless adecuada para una SPA que consume la API directamente. BCrypt 4.0.3 es la libreria .NET mas usada para hashing de contrasenas con factor de coste configurable.

### Next.js 15 + React 19 + App Router
**Evidencia:** Estructura de directorios `app/`, uso de `"use client"` en componentes interactivos, `layout.tsx` como root layout, `redirect()` del modulo `next/navigation`.  
**Justificacion inferida:** El App Router de Next.js 15 permite Server Components por defecto con hidratacion selectiva del cliente. Las paginas de autenticacion y dashboard usan `"use client"` porque necesitan estado y efectos.

### Tailwind CSS 3 + Google Fonts (Manrope)
**Evidencia:** `globals.css` importa Manrope desde `fonts.googleapis.com`; `tailwind.config.ts` define colores custom (`ink`, `mist`, `lake`, `ember`) y la familia `Manrope` como `sans`.  
**Justificacion inferida:** Tailwind permite un sistema de diseno consistente sin CSS custom adicional. La paleta custom sugiere una identidad visual definida para la app.

### localStorage para tokens JWT
**Evidencia:** `lib/auth.ts` — `window.localStorage.setItem(TOKEN_KEY, token)` con clave `savings_app_token`.  
**Nota de compatibilidad:** localStorage es vulnerable a XSS. Una alternativa mas segura seria `httpOnly cookies`. Esto es una decision de diseno explicita (o una simplificacion para desarrollo).

---

## 4. Arquitectura y Patrones de Diseno

### Patron: Layered Architecture (Backend)

```
Request → Endpoints (route handlers)
              ↓
          Services (business logic)
              ↓
          AppDbContext (data access — EF Core)
              ↓
          SQLite
```

Evidencia directa: separacion fisica en carpetas `Endpoints/`, `Services/`, `Data/`, `Models/`, `DTOs/`.

### Patron: DTO (Data Transfer Object)
**Evidencia:** `DTOs/AuthDtos.cs`, `AccountDtos.cs`, `TransactionDtos.cs` usan `record` types inmutables para entrada/salida de la API, desacoplados de las entidades de dominio en `Models/`.

### Patron: Extension Methods para registro de rutas
**Evidencia:** `AuthEndpoints.MapAuthEndpoints(this IEndpointRouteBuilder app)` — convencion de Minimal APIs para organizar endpoints en archivos separados sin perder la API fluente.

### Patron: Typed API Client (Frontend)
**Evidencia:** `lib/api.ts` — funcion `apiFetch<T>` generica que centraliza autenticacion, headers y manejo de errores. Los tipos `Account`, `Transaction`, `PagedTransactions`, `AuthResponse` estan definidos en el mismo archivo.

### Patron: Route Groups con autenticacion (Next.js App Router)
**Evidencia:** Directorio `app/(auth)/` — los parentesis indican un Route Group que agrupa `/login` y `/register` sin afectar la URL. La ruta `/dashboard` y `/accounts/[id]` son rutas protegidas por verificacion de token en cliente.

---

## 5. Diagrama de Dependencias Principales (PlantUML)

```plantuml
@startuml SavingsApp-Tech-Stack

skinparam componentStyle rectangle
skinparam backgroundColor #FAFAFA
skinparam ArrowColor #0f766e
skinparam ComponentBorderColor #0f172a

title SavingsApp — Diagrama de Componentes

package "SavingsApp.Web (Next.js 15 / React 19)" {
  [app/layout.tsx\nRoot Layout] as RootLayout
  [app/(auth)/login\napp/(auth)/register] as AuthPages
  [app/dashboard] as Dashboard
  [app/accounts/[id]] as AccountDetail
  [lib/api.ts\napiFetch<T>] as ApiClient
  [lib/auth.ts\nlocalStorage JWT] as AuthStore
  [components/\nAccountCard\nDepositWithdrawForm\nTransactionList] as Components

  RootLayout --> AuthPages
  RootLayout --> Dashboard
  RootLayout --> AccountDetail
  Dashboard --> Components
  AccountDetail --> Components
  AuthPages --> ApiClient
  Dashboard --> ApiClient
  AccountDetail --> ApiClient
  ApiClient --> AuthStore
}

package "SavingsApp.Api (ASP.NET Core 9)" {
  [Program.cs\nMinimal API Bootstrap] as Bootstrap
  [Endpoints\nAuth / Account / Transaction] as Endpoints
  [Services\nAuthService / AccountService\nTransactionService] as Services
  [AppDbContext\nEntity Framework Core 9] as EFCore
  [JwtConfiguration\nHS256 / 8h expiry] as JWT
  [BCrypt.Net-Next 4.0.3\nPassword Hashing] as BCrypt

  Bootstrap --> Endpoints
  Bootstrap --> EFCore
  Endpoints --> Services
  Services --> EFCore
  Services --> JWT
  Services --> BCrypt
}

database "SQLite\nsavingsapp.db" as DB {
  [Users]
  [Accounts]
  [Transactions]
}

cloud "Google Fonts CDN" as GFonts {
  [Manrope]
}

ApiClient --> Endpoints : "HTTP REST\nBearer JWT\nPort 5000"
EFCore --> DB : "EF Core\nEnsureCreatedAsync"
RootLayout ..> GFonts : "@import CSS"

note right of AuthStore
  Token almacenado en
  localStorage bajo la clave
  "savings_app_token"
end note

note right of DB
  EnsureCreatedAsync()
  (no migrations)
  Seed demo user en arranque
end note

@enduml
```

---

## 6. Consideraciones de Compatibilidad y Versiones

| Consideracion | Detalle |
|---|---|
| **React 19 + Next.js 15** | React 19 es la version requerida por Next.js 15. Algunas librerias de terceros pueden no ser compatibles aun con React 19. No hay librerias de UI externas en este proyecto, por lo que no hay conflictos actuales. |
| **Node.js ~22** | Inferido de `@types/node ^22`. Next.js 15 requiere Node.js >= 18.18.0. Node 22 es LTS desde octubre 2024 — compatible. |
| **.NET 9** | Version de soporte estandar (STS, no LTS). .NET 10 LTS estara disponible en noviembre 2025. Para produccion, considerar si la politica de parches del equipo acepta STS. |
| **SQLite en produccion** | SQLite no soporta escrituras concurrentes ni escalado horizontal. Adecuado para desarrollo y demos; para produccion se recomienda migrar a PostgreSQL o SQL Server con cambios minimos en la configuracion de EF Core. |
| **EnsureCreatedAsync vs MigrateAsync** | `EnsureCreatedAsync` crea el schema si no existe pero **no aplica migraciones incrementales**. Cualquier cambio en el modelo en produccion requeriria recrear la base de datos o aplicar SQL manual. |
| **JWT en localStorage** | Vulnerable a ataques XSS. Para produccion se recomienda `httpOnly cookies` con `SameSite=Strict`. |
| **CORS hardcodeado a origen unico** | `WithOrigins(config["Frontend:Origin"])` — solo acepta un origen. En despliegues multi-dominio o con CDN requerira ajuste. |
| **Clave JWT con fallback a dev key** | `JwtConfiguration.cs` usa `"super-secret-dev-key-change-me-123"` si `Jwt:Key` no esta configurada. **Critico en produccion**: la variable de entorno debe sobreescribir este valor siempre. |
| **Tailwind CSS 3.x** | La migracion a Tailwind 4 (lanzado en 2025) implicaria cambios en la configuracion (`tailwind.config.ts` y `postcss.config.js`) ya que v4 abandona el archivo de config tradicional. |

---

## 7. Dependencias Principales y su Proposito

### Backend (NuGet)

| Paquete | Version | Proposito |
|---|---|---|
| `Microsoft.EntityFrameworkCore.Sqlite` | 9.0.0 | ORM + driver SQLite |
| `Microsoft.EntityFrameworkCore.Design` | 9.0.0 | Herramientas de scaffold y migraciones (dev-time only) |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 9.0.0 | Middleware de validacion de JWT Bearer tokens |
| `BCrypt.Net-Next` | 4.0.3 | Hashing y verificacion de contrasenas con BCrypt |

### Frontend (npm — production)

| Paquete | Version | Proposito |
|---|---|---|
| `next` | ^15.0.0 | Framework fullstack React con App Router, SSR y optimizaciones |
| `react` | ^19.0.0 | Libreria UI — renderizado de componentes |
| `react-dom` | ^19.0.0 | Enlace de React con el DOM del navegador |

### Frontend (npm — devDependencies)

| Paquete | Version | Proposito |
|---|---|---|
| `typescript` | ^5.7.2 | Compilador y sistema de tipos |
| `tailwindcss` | ^3.4.17 | Framework CSS utility-first |
| `postcss` | ^8.4.49 | Procesador CSS (requerido por Tailwind) |
| `autoprefixer` | ^10.4.20 | Plugin PostCSS para prefijos CSS cross-browser |
| `@types/node` | ^22.10.1 | Tipos TypeScript para APIs de Node.js |
| `@types/react` | ^19.0.2 | Tipos TypeScript para React |
| `@types/react-dom` | ^19.0.2 | Tipos TypeScript para React DOM |
