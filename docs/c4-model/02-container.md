# C4 Model — Level 2: Container Diagram

> Generated: 2026-04-09  
> Proyecto: SavingsApp  
> Evidence source: `Program.cs`, `lib/api.ts`, `lib/auth.ts`, `SavingsApp.Api.csproj`, `package.json`, `tsconfig.json`, `next.config.ts`, `AppDbContext.cs`, `globals.css`

---

## 1. Diagrama C4 — Contenedores

```plantuml
@startuml C4-Container-SavingsApp

!include https://raw.githubusercontent.com/plantuml-stdlib/C4-PlantUML/master/C4_Container.puml

LAYOUT_TOP_DOWN()
LAYOUT_WITH_LEGEND()

title C4 Container Diagram — SavingsApp

' ─── Personas ───────────────────────────────────────────────────────────────

Person(anonymous_user, "Usuario Anonimo", "Accede al sistema para\nregistrarse o iniciar sesion.")

Person(authenticated_user, "Usuario Autenticado", "Gestiona cuentas bancarias\ny transacciones personales.")

' ─── Sistema principal ──────────────────────────────────────────────────────

System_Boundary(savings_app, "SavingsApp") {

  Container(web_app, "Web Application", "Next.js 15 / React 19 / TypeScript", "Entrega la interfaz de usuario al navegador.\nImplementa App Router con rutas protegidas,\npaginas de autenticacion y gestion de cuentas.\nEjecuta en Node.js en el servidor y como\nJavaScript en el navegador del cliente.")

  Container(api_app, "REST API", "ASP.NET Core 9 / Minimal APIs / .NET 9", "Expone endpoints HTTP para autenticacion,\ngestion de cuentas y transacciones.\nVerifica JWT en cada peticion protegida.\nCalcula saldos y valida reglas de negocio.")

  ContainerDb(sqlite_db, "Database", "SQLite 3 / EF Core 9", "Almacena usuarios, cuentas y transacciones.\nBase de datos de archivo unico (savingsapp.db).\nSchema creado con EnsureCreatedAsync.\nSeed de usuario demo en cada arranque.")

}

' ─── Sistemas externos ──────────────────────────────────────────────────────

System_Ext(google_fonts, "Google Fonts CDN", "Provee la fuente tipografica Manrope\n(pesos 400–800) via CSS @import.")

' ─── Relaciones ─────────────────────────────────────────────────────────────

Rel(anonymous_user, web_app, "Accede a /login y /register", "HTTPS / HTML+JS")
Rel(authenticated_user, web_app, "Navega al dashboard y cuentas", "HTTPS / HTML+JS")

Rel(anonymous_user, api_app, "POST /auth/register\nPOST /auth/login", "HTTP / JSON")
Rel(authenticated_user, api_app, "GET|POST /accounts\nGET|POST /accounts/{id}/*", "HTTP / JSON\nBearer JWT")

Rel(web_app, api_app, "Llama a la API desde el navegador\n(NEXT_PUBLIC_API_BASE_URL)", "HTTP / JSON\nBearer JWT")
Rel(api_app, sqlite_db, "Lee y escribe entidades via ORM", "EF Core / SQLite driver")
Rel(web_app, google_fonts, "Carga fuente Manrope al iniciar", "HTTPS / CSS @import")

@enduml
```

---

## 2. Descripcion Detallada de cada Contenedor

### Contenedor 1 — Web Application (`SavingsApp.Web`)

| Campo | Detalle |
|---|---|
| **Tecnologia** | Next.js 15, React 19, TypeScript 5.7, Tailwind CSS 3.4 |
| **Runtime** | Node.js ~22 (servidor); V8 / navegador del cliente |
| **Puerto** | `3000` (desarrollo) |
| **Proceso de arranque** | `npm run dev` (dev) / `next build && next start` (prod) |

**Responsabilidades principales:**

- Renderizar las paginas de la aplicacion mediante el App Router de Next.js 15.
- Gestionar el flujo de autenticacion: detectar si el usuario tiene token en `localStorage` y redirigir a `/login` o `/dashboard` segun corresponda.
- Realizar llamadas HTTP a la REST API desde el contexto del navegador (Client Components marcados con `"use client"`).
- Mostrar el listado de cuentas, detalles de cuenta e historial de transacciones paginado.
- Exponer formularios de deposito/retiro con manejo de errores de API.

**Interfaces expuestas (rutas HTTP):**

| Ruta | Tipo | Descripcion |
|---|---|---|
| `/` | Server redirect | Redirige a `/dashboard` |
| `/login` | Client page | Formulario de inicio de sesion |
| `/register` | Client page | Formulario de registro |
| `/dashboard` | Client page | Vista principal con lista de cuentas |
| `/accounts/[id]` | Client page | Detalle de cuenta y transacciones |

**Modulos internos clave:**

| Archivo | Proposito |
|---|---|
| `lib/api.ts` | Cliente HTTP tipado (`apiFetch<T>`), manejo centralizado de errores `ApiError` |
| `lib/auth.ts` | Gestion del token JWT en `localStorage` (`getToken`, `setToken`, `clearToken`, `isAuthenticated`) |
| `components/AccountCard.tsx` | Tarjeta de cuenta con enlace a detalle |
| `components/DepositWithdrawForm.tsx` | Formulario de operaciones sobre cuenta |
| `components/TransactionList.tsx` | Lista paginada de transacciones |

---

### Contenedor 2 — REST API (`SavingsApp.Api`)

| Campo | Detalle |
|---|---|
| **Tecnologia** | ASP.NET Core 9, Minimal APIs, .NET 9, EF Core 9 |
| **Runtime** | .NET 9 CLR / Kestrel HTTP server |
| **Puerto** | `5000` (desarrollo) |
| **Proceso de arranque** | `dotnet run` |

**Responsabilidades principales:**

- Registrar y autenticar usuarios con BCrypt (hashing) y JWT HS256 (tokens de 8 horas).
- Autorizar peticiones validando el JWT Bearer en el header `Authorization`.
- Gestionar el ciclo de vida de cuentas bancarias por usuario.
- Registrar depositos y retiros, validando que no se permita un retiro mayor al saldo disponible.
- Calcular el saldo de cada cuenta como la suma de sus transacciones.
- Inicializar el schema de la base de datos con `EnsureCreatedAsync` y sembrar datos de demo.
- Responder errores estructurados usando `ProblemDetails` (RFC 7807).

**Endpoints expuestos:**

| Metodo | Ruta | Auth | Descripcion |
|---|---|---|---|
| `POST` | `/auth/register` | No | Registro de nuevo usuario |
| `POST` | `/auth/login` | No | Login, devuelve JWT |
| `GET` | `/accounts` | JWT | Lista cuentas del usuario autenticado |
| `POST` | `/accounts` | JWT | Crea nueva cuenta |
| `GET` | `/accounts/{id}` | JWT | Detalle de cuenta con saldo |
| `GET` | `/accounts/{id}/transactions` | JWT | Historial paginado de transacciones |
| `POST` | `/accounts/{id}/deposit` | JWT | Registra un deposito |
| `POST` | `/accounts/{id}/withdraw` | JWT | Registra un retiro (valida saldo) |
| `GET` | `/` | No | Health check — `{ message: "Savings API is running." }` |

**Modulos internos clave:**

| Namespace / Carpeta | Proposito |
|---|---|
| `Endpoints/` | Handlers de rutas con `MapGroup` — `AuthEndpoints`, `AccountEndpoints`, `TransactionEndpoints` |
| `Services/` | Logica de negocio — `AuthService`, `AccountService`, `TransactionService` |
| `Data/AppDbContext` | Contexto EF Core, definicion de relaciones y constraints |
| `Models/` | Entidades de dominio — `User`, `Account`, `Transaction` |
| `DTOs/` | Records inmutables para entrada/salida — desacoplados del modelo |
| `Security/JwtConfiguration` | Validacion de longitud de clave, lectura de config JWT |

**CORS configurado para:**

```
Origin: http://localhost:3000  (o valor de Frontend:Origin en config)
Methods: ANY
Headers: ANY
```

---

### Contenedor 3 — Database (`savingsapp.db`)

| Campo | Detalle |
|---|---|
| **Tecnologia** | SQLite 3 (embebido), EF Core 9 SQLite provider |
| **Ubicacion** | Archivo `SavingsApp.Api/savingsapp.db` |
| **Inicializacion** | `EnsureCreatedAsync()` en arranque de `Program.cs` |

**Responsabilidades principales:**

- Persistir las entidades del dominio: `Users`, `Accounts`, `Transactions`.
- Garantizar unicidad de email por usuario (indice unico en `Users.Email`).
- Hacer cumplir la integridad referencial con `CASCADE` en eliminacion (User → Accounts → Transactions).

**Schema (derivado de `AppDbContext.OnModelCreating`):**

| Tabla | Campos clave | Constraints |
|---|---|---|
| `Users` | `Id` (GUID PK), `Email` (max 200), `PasswordHash` | `UNIQUE(Email)` |
| `Accounts` | `Id` (GUID PK), `Name`, `Type` (max 20), `Currency` (max 3), `UserId` (FK) | `FK → Users` con CASCADE |
| `Transactions` | `Id` (GUID PK), `AccountId` (FK), `Type`, `Amount` (decimal 18,2), `Description`, `CreatedAtUtc` | `FK → Accounts` con CASCADE |

**Limitaciones conocidas:**

- SQLite no soporta escrituras concurrentes de multiples procesos.
- `EnsureCreatedAsync` no aplica cambios de schema incrementales; cualquier modificacion al modelo requiere recrear la base de datos o SQL manual.
- El archivo `savingsapp.db` esta excluido del control de versiones por `.gitignore` (`*.db`).

---

## 3. Tabla de Tecnologias por Contenedor

| Contenedor | Lenguaje | Framework | Runtime | Version |
|---|---|---|---|---|
| Web Application | TypeScript | Next.js / React | Node.js | Next.js ^15.0.0 / React ^19.0.0 / TS ^5.7.2 |
| REST API | C# | ASP.NET Core / Minimal APIs | .NET CLR | .NET 9 / ASP.NET Core 9.0.0 |
| Database | SQL | EF Core (ORM) | SQLite 3 | EF Core 9.0.0 / SQLite UNKNOWN |

**Dependencias externas por contenedor:**

| Contenedor | Paquete | Version | Proposito |
|---|---|---|---|
| REST API | `Microsoft.AspNetCore.Authentication.JwtBearer` | 9.0.0 | Middleware JWT |
| REST API | `Microsoft.EntityFrameworkCore.Sqlite` | 9.0.0 | ORM + driver SQLite |
| REST API | `BCrypt.Net-Next` | 4.0.3 | Hashing de contrasenas |
| Web Application | `tailwindcss` | ^3.4.17 | Estilos utility-first |
| Web Application | `postcss` + `autoprefixer` | ^8.4.49 / ^10.4.20 | Pipeline CSS |

---

## 4. Protocolos de Comunicacion

### Relacion: Navegador → Web Application (Next.js)

| Campo | Detalle |
|---|---|
| **Protocolo** | HTTP 1.1 / HTTPS |
| **Formato** | HTML, JavaScript, CSS (Server Components + Client hydration) |
| **Autenticacion** | Ninguna (la app es publica; la proteccion de rutas es en cliente) |
| **Evidencia** | `next.config.ts` — `reactStrictMode: true`; estructura App Router en `app/` |

### Relacion: Navegador → REST API (llamadas directas desde cliente)

| Campo | Detalle |
|---|---|
| **Protocolo** | HTTP 1.1 (dev en `http://localhost:5000`) |
| **Formato** | JSON (`Content-Type: application/json`) |
| **Autenticacion** | Bearer JWT en header `Authorization` (excepto `/auth/*`) |
| **Variable de entorno** | `NEXT_PUBLIC_API_BASE_URL` — prefijo `NEXT_PUBLIC` confirma que es una variable expuesta al navegador |
| **Evidencia** | `lib/api.ts:3` — `process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000"`; `lib/api.ts:52` — `headers.set("Authorization", \`Bearer ${token}\`)` |
| **Manejo de errores** | Respuestas `!response.ok` lanzan `ApiError(detail \|\| title, status)` |

### Relacion: REST API → Database (SQLite)

| Campo | Detalle |
|---|---|
| **Protocolo** | Acceso a archivo local via SQLite C library (embebido en proceso .NET) |
| **ORM** | Entity Framework Core 9 — LINQ a SQL generado automaticamente |
| **Connection string** | `Data Source=savingsapp.db` (relativo al directorio de trabajo) |
| **Evidencia** | `Program.cs:13` — `options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=savingsapp.db")` |
| **Transacciones** | EF Core gestiona transacciones implicitas por `SaveChangesAsync` |

### Relacion: Navegador → Google Fonts CDN

| Campo | Detalle |
|---|---|
| **Protocolo** | HTTPS |
| **Formato** | CSS (descriptor de fuente) + WOFF2 (archivos de fuente) |
| **Cuando** | En cada carga inicial de la pagina (antes del primer render) |
| **Evidencia** | `app/globals.css:1` — `@import url("https://fonts.googleapis.com/css2?family=Manrope:wght@400;500;600;700;800&display=swap")` |

---

## 5. Consideraciones de Deployment

### Topologia actual (desarrollo local)

```
[Maquina del desarrollador]
  ├── Node.js process  → SavingsApp.Web  :3000  (npm run dev)
  ├── .NET process     → SavingsApp.Api  :5000  (dotnet run)
  └── Filesystem       → savingsapp.db          (archivo local)
```

Ambos procesos corren en la misma maquina. La variable `NEXT_PUBLIC_API_BASE_URL=http://localhost:5000` conecta el frontend con el backend.

### No existe configuracion de produccion (Not found)

| Aspecto | Estado | Detalle |
|---|---|---|
| Dockerfile | **Not found** | No hay contenedorizacion definida |
| docker-compose | **Not found** | No hay orquestacion local por contenedores |
| CI/CD | **Not found** | No hay `.github/workflows`, `.gitlab-ci.yml` ni equivalente |
| Variables de entorno de produccion | **Not found** | Solo documentadas en `README.md`, no en archivos `.env.example` comprometidos |
| Reverse proxy / HTTPS | **Not found** | No hay configuracion de nginx, Caddy ni certificados |

### Consideraciones para un eventual despliegue a produccion

| Consideracion | Riesgo | Recomendacion |
|---|---|---|
| SQLite en servidor compartido | ALTO — sin escrituras concurrentes ni replicacion | Migrar a PostgreSQL cambiando solo `UseSqlite` por `UseNpgsql` y el paquete NuGet |
| `EnsureCreatedAsync` en produccion | ALTO — no aplica migraciones incrementales | Reemplazar por `MigrateAsync()` y generar migraciones con `dotnet ef migrations add` |
| JWT en `localStorage` | MEDIO — vulnerable a XSS | Considerar `httpOnly` cookies con `SameSite=Strict` |
| Clave JWT fallback a valor hardcodeado | CRITICO — `"super-secret-dev-key-change-me-123"` si `Jwt:Key` no esta configurada | Configurar `Jwt__Key` como secreto de entorno en produccion; nunca usar el fallback |
| CORS abierto a cualquier metodo/header | BAJO en dev — revisar en prod | Restringir metodos y headers permitidos al minimo necesario |
| Google Fonts via `@import` en CSS | BAJO — dependencia de red externa en cada carga | Auto-alojar la fuente con `next/font` para eliminar la dependencia y mejorar performance |
| `NEXT_PUBLIC_API_BASE_URL` hardcodeado a `localhost` | ALTO — el build de produccion embebe la URL | Configurar la variable correctamente antes del `next build` (el valor se incrusta en el bundle JS) |
