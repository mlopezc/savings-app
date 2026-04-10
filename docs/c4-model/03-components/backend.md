# C4 Model — Level 3: Components — REST API (`SavingsApp.Api`)

> Generated: 2026-04-09  
> Contenedor: `SavingsApp.Api` — ASP.NET Core 9 / Minimal APIs / .NET 9  
> Evidence source: `Program.cs`, `Endpoints/`, `Services/`, `Data/AppDbContext.cs`, `Models/`, `DTOs/`, `Security/JwtConfiguration.cs`, `SavingsApp.Api.csproj`

---

## 1. Diagrama C4 — Componentes del Backend

```plantuml
@startuml C4-Component-Backend-SavingsApp

!include https://raw.githubusercontent.com/plantuml-stdlib/C4-PlantUML/master/C4_Component.puml

LAYOUT_TOP_DOWN()
LAYOUT_WITH_LEGEND()

title C4 Component Diagram — SavingsApp.Api (REST API)

' ─── Actor externo ──────────────────────────────────────────────────────────

Person(browser_client, "Navegador / Cliente", "Envia peticiones HTTP con\no sin JWT Bearer token.")

' ─── Contenedor: REST API ───────────────────────────────────────────────────

Container_Boundary(api, "SavingsApp.Api — REST API") {

  ' -- Capa: Middleware / Bootstrap --
  Component(program, "Bootstrap (Program.cs)", "ASP.NET Core 9 / Kestrel", "Configura DI, middleware pipeline,\nCORS, autenticacion JWT, mapeo de\nendpoints, seed de datos y arranque\ndel servidor Kestrel.")

  Component(jwt_middleware, "JWT Bearer Middleware", "Microsoft.AspNetCore\n.Authentication.JwtBearer 9.0.0", "Intercepta peticiones entrantes,\nvalida el token HS256 y puebla\nel ClaimsPrincipal del contexto HTTP.\nValidacion de issuer, audience,\nlifetime y firma.")

  ' -- Capa: Endpoints --
  Component(auth_endpoints, "AuthEndpoints", "C# / Minimal API\nMapGroup(\"/auth\")", "Expone POST /auth/register y\nPOST /auth/login. Delega logica\na AuthService. Devuelve AuthResponse\ncon token JWT y email.")

  Component(account_endpoints, "AccountEndpoints", "C# / Minimal API\nMapGroup(\"/accounts\")", "Expone GET y POST /accounts,\nGET /accounts/{id}.\nRequiere autenticacion JWT.\nExtrae userId del claim\nNameIdentifier.")

  Component(transaction_endpoints, "TransactionEndpoints", "C# / Minimal API\nMapGroup(\"/accounts/{id}\")", "Expone GET /transactions,\nPOST /deposit y POST /withdraw\npara una cuenta especifica.\nRequiere autenticacion JWT.")

  ' -- Capa: Services --
  Component(auth_service, "AuthService", "C# / Scoped DI", "Registra usuarios hasheando la\ncontrasena con BCrypt. Valida\ncredenciales con BCrypt.Verify.\nGenera tokens JWT firmados HS256\ncon expiracion de 8 horas.")

  Component(account_service, "AccountService", "C# / Scoped DI", "Crea y lista cuentas del usuario.\nCalcula el saldo como suma\nde transacciones. Verifica\npropiedad del recurso antes\nde operar.")

  Component(transaction_service, "TransactionService", "C# / Scoped DI", "Registra depositos (Amount > 0)\ny retiros (Amount < 0). Valida\nque el saldo sea suficiente antes\nde un retiro. Devuelve transacciones\npaginadas ordenadas por fecha DESC.")

  ' -- Capa: Security --
  Component(jwt_config, "JwtConfiguration", "C# / static class", "Lee Jwt:Key, Jwt:Issuer y\nJwt:Audience de IConfiguration.\nValida que la clave tenga >= 32 bytes.\nProvee valores por defecto para\nentorno de desarrollo.")

  ' -- Capa: Data --
  Component(db_context, "AppDbContext", "Entity Framework Core 9\nDbContext", "Define DbSets para Users, Accounts\ny Transactions. Configura indices,\nconstraints, longitudes maximas\ny relaciones con CASCADE en\nOnModelCreating.")

  ' -- Capa: Models --
  Component(models, "Domain Models\n(User, Account, Transaction)", "C# POCO / record classes", "Entidades de dominio con Guid PKs.\nUser tiene lista de Accounts;\nAccount tiene lista de Transactions.\nSin logica de negocio — solo datos.")

  ' -- Capa: DTOs --
  Component(dtos, "DTOs\n(Auth, Account, Transaction)", "C# record types (inmutables)", "Contratos de entrada/salida de la API.\nDesacoplados de los modelos de dominio.\nAuthDtos, AccountDtos, TransactionDtos.\nPagedTransactionsResponse para paginacion.")

}

' ─── Base de datos externa al contenedor ────────────────────────────────────

ContainerDb(sqlite_db, "Database", "SQLite 3", "Archivo savingsapp.db.\nTablas: Users, Accounts, Transactions.")

' ─── Relaciones ─────────────────────────────────────────────────────────────

' Entrada
Rel(browser_client, jwt_middleware, "Toda peticion entrante pasa por aqui", "HTTP / Bearer JWT")
Rel(jwt_middleware, auth_endpoints, "Peticiones a /auth/* (sin auth requerida)", "HTTP pipeline")
Rel(jwt_middleware, account_endpoints, "Peticiones a /accounts/* (JWT validado)", "HTTP pipeline + ClaimsPrincipal")
Rel(jwt_middleware, transaction_endpoints, "Peticiones a /accounts/{id}/* (JWT validado)", "HTTP pipeline + ClaimsPrincipal")

' Bootstrap → Endpoints (registro)
Rel(program, auth_endpoints, "Registra rutas en arranque", "MapAuthEndpoints()")
Rel(program, account_endpoints, "Registra rutas en arranque", "MapAccountEndpoints()")
Rel(program, transaction_endpoints, "Registra rutas en arranque", "MapTransactionEndpoints()")
Rel(program, db_context, "Inicializa schema y ejecuta seed", "EnsureCreatedAsync()")

' Endpoints → Services
Rel(auth_endpoints, auth_service, "Delega registro y login", "DI / metodos async")
Rel(account_endpoints, account_service, "Delega CRUD de cuentas", "DI / metodos async")
Rel(transaction_endpoints, transaction_service, "Delega operaciones y listado", "DI / metodos async")

' Services → Security
Rel(auth_service, jwt_config, "Obtiene clave, issuer y audience", "static call")

' Services → Data
Rel(auth_service, db_context, "Consulta y persiste Users", "EF Core LINQ / async")
Rel(account_service, db_context, "Consulta y persiste Accounts", "EF Core LINQ / async")
Rel(transaction_service, db_context, "Consulta y persiste Transactions", "EF Core LINQ / async")

' Services → DTOs (uso de records)
Rel(auth_service, dtos, "Produce AuthResponse", "C# record instantiation")
Rel(account_service, dtos, "Produce AccountResponse, AmountRequest", "C# record instantiation")
Rel(transaction_service, dtos, "Produce PagedTransactionsResponse", "C# record instantiation")

' Data → Models
Rel(db_context, models, "Mapea entidades via EF Core", "ORM entity mapping")

' Data → DB externo
Rel(db_context, sqlite_db, "Lee y escribe via EF Core SQLite provider", "SQLite / archivo local")

@enduml
```

---

## 2. Descripcion de cada Componente

### Bootstrap (`Program.cs`)

| Campo | Detalle |
|---|---|
| **Archivo** | `SavingsApp.Api/Program.cs` |
| **Tipo** | Top-level program statement (.NET 9) |
| **Patron** | Composition Root — unico lugar donde se ensambla el grafo de dependencias |

Configura en orden:
1. `AddProblemDetails()` — respuestas de error estructuradas RFC 7807
2. `AddDbContext<AppDbContext>` — registra EF Core con SQLite
3. `AddScoped<AuthService/AccountService/TransactionService>` — servicios con lifetime por request
4. JWT Bearer authentication con parametros de validacion completos
5. CORS con origen unico desde configuracion
6. Mapeo de endpoints mediante extension methods
7. `EnsureCreatedAsync` + seed de datos demo al arrancar

---

### JWT Bearer Middleware

| Campo | Detalle |
|---|---|
| **Paquete** | `Microsoft.AspNetCore.Authentication.JwtBearer` v9.0.0 |
| **Configuracion** | `Program.cs:24-38` |
| **Algoritmo** | HS256 (`HmacSha256`) |

Valida en cada peticion: issuer, audience, lifetime y firma criptografica. Si la validacion es exitosa, puebla `HttpContext.User` con los claims del token (sub, email, NameIdentifier). Los endpoints marcados con `.RequireAuthorization()` rechazan con `401` si el claim no esta presente.

---

### AuthEndpoints

| Campo | Detalle |
|---|---|
| **Archivo** | `Endpoints/AuthEndpoints.cs` |
| **Grupo de rutas** | `/auth` |
| **Autenticacion** | No requerida en ninguna ruta del grupo |

| Ruta | Metodo | Descripcion |
|---|---|---|
| `/auth/register` | `POST` | Llama `authService.RegisterAsync`. Devuelve `200 AuthResponse` o `400 ProblemDetails` |
| `/auth/login` | `POST` | Llama `authService.ValidateCredentialsAsync`. Devuelve `200 AuthResponse` o `401 ProblemDetails` |

---

### AccountEndpoints

| Campo | Detalle |
|---|---|
| **Archivo** | `Endpoints/AccountEndpoints.cs` |
| **Grupo de rutas** | `/accounts` |
| **Autenticacion** | JWT requerida — extrae `userId` de `ClaimTypes.NameIdentifier` |

| Ruta | Metodo | Descripcion |
|---|---|---|
| `/accounts` | `GET` | Lista cuentas del usuario con saldo calculado |
| `/accounts` | `POST` | Crea nueva cuenta (Name + Type) |
| `/accounts/{id}` | `GET` | Detalle de cuenta con saldo — verifica propiedad |

---

### TransactionEndpoints

| Campo | Detalle |
|---|---|
| **Archivo** | `Endpoints/TransactionEndpoints.cs` |
| **Grupo de rutas** | `/accounts/{id}` |
| **Autenticacion** | JWT requerida |

| Ruta | Metodo | Descripcion |
|---|---|---|
| `/accounts/{id}/transactions` | `GET` | Listado paginado — parametros `page` y `pageSize` |
| `/accounts/{id}/deposit` | `POST` | Registra deposito (Amount positivo) |
| `/accounts/{id}/withdraw` | `POST` | Registra retiro — valida saldo suficiente |

---

### AuthService

| Campo | Detalle |
|---|---|
| **Archivo** | `Services/AuthService.cs` |
| **DI Lifetime** | `Scoped` (una instancia por request HTTP) |
| **Dependencias** | `AppDbContext`, `IConfiguration` (inyectadas por constructor primario) |

Responsabilidades:
- Normaliza emails (`Trim().ToLowerInvariant()`) antes de persistir o consultar
- Verifica unicidad de email con `AnyAsync` antes de registrar
- Hashea contrasenas con `BCrypt.Net.BCrypt.HashPassword`
- Verifica contrasenas con `BCrypt.Net.BCrypt.Verify`
- Genera JWT con claims: `sub`, `email`, `NameIdentifier`, `ClaimTypes.Email`; expiracion 8 horas

---

### AccountService

| Campo | Detalle |
|---|---|
| **Archivo** | `Services/AccountService.cs` |
| **DI Lifetime** | `Scoped` |
| **Dependencias** | `AppDbContext` |

Responsabilidades:
- Filtra cuentas siempre por `UserId` — un usuario no puede ver cuentas de otro
- Calcula saldo dinamicamente: `transactions.Sum(t => t.Amount)`
- Currency por defecto: `"USD"` en la entidad `Account`

---

### TransactionService

| Campo | Detalle |
|---|---|
| **Archivo** | `Services/TransactionService.cs` |
| **DI Lifetime** | `Scoped` |
| **Dependencias** | `AppDbContext` |

Responsabilidades:
- Depositos: crea `Transaction` con `Amount` positivo y `Type = "Deposit"`
- Retiros: calcula saldo actual, rechaza si `Amount > balance`, crea `Transaction` con `Amount` negativo y `Type = "Withdrawal"`
- Paginacion: `Skip((page - 1) * pageSize).Take(pageSize)` con ordenacion `DESC` por `CreatedAtUtc`

---

### JwtConfiguration

| Campo | Detalle |
|---|---|
| **Archivo** | `Security/JwtConfiguration.cs` |
| **Tipo** | Clase estatica con metodos de lectura de configuracion |

Lee `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience` de `IConfiguration`. Lanza `InvalidOperationException` si la clave tiene menos de 32 bytes (`MinimumKeyLengthBytes = 32`). Provee valores por defecto para desarrollo local.

---

### AppDbContext

| Campo | Detalle |
|---|---|
| **Archivo** | `Data/AppDbContext.cs` |
| **Hereda de** | `Microsoft.EntityFrameworkCore.DbContext` |
| **Constructor** | Constructor primario C# 12 — `AppDbContext(DbContextOptions<AppDbContext> options)` |

`OnModelCreating` configura:
- `Users.Email` — indice unico, max 200 chars
- `Account.Type` — max 20 chars; `Account.Currency` — max 3 chars
- `Transaction.Amount` — tipo columna `decimal(18,2)`
- Relacion `User → Accounts`: `HasMany/WithOne`, `DeleteBehavior.Cascade`
- Relacion `Account → Transactions`: `HasMany/WithOne`, `DeleteBehavior.Cascade`

---

### Domain Models

| Archivo | Entidad | Campos clave |
|---|---|---|
| `Models/User.cs` | `User` | `Guid Id`, `string Email`, `string PasswordHash`, `List<Account> Accounts` |
| `Models/Account.cs` | `Account` | `Guid Id`, `string Name`, `string Type`, `string Currency = "USD"`, `Guid UserId`, `List<Transaction> Transactions` |
| `Models/Transaction.cs` | `Transaction` | `Guid Id`, `Guid AccountId`, `string Type`, `decimal Amount`, `string Description`, `DateTime CreatedAtUtc` |

Son POCOs sin logica de negocio. El saldo no se persiste — se calcula siempre desde las transacciones.

---

### DTOs

| Archivo | Records | Proposito |
|---|---|---|
| `DTOs/AuthDtos.cs` | `RegisterRequest`, `LoginRequest`, `AuthResponse` | Entrada y salida de los endpoints de auth |
| `DTOs/AccountDtos.cs` | `CreateAccountRequest`, `AccountResponse`, `AccountDetailResponse`, `AmountRequest` | Entrada y salida de endpoints de cuentas y operaciones |
| `DTOs/TransactionDtos.cs` | `TransactionResponse`, `PagedTransactionsResponse` | Salida del historial paginado |

Records inmutables de C# — garantizan que los contratos de la API no filtren propiedades internas de los modelos (como `PasswordHash`).

---

## 3. Tabla de Responsabilidades

| Componente | Lee de | Escribe en | Llama a |
|---|---|---|---|
| Bootstrap | `IConfiguration` | — | Todos los componentes (registro DI) |
| JWT Middleware | Header HTTP `Authorization` | `HttpContext.User` | — |
| AuthEndpoints | `RegisterRequest`, `LoginRequest` | HTTP Response | `AuthService` |
| AccountEndpoints | JWT Claims, `CreateAccountRequest` | HTTP Response | `AccountService` |
| TransactionEndpoints | JWT Claims, `AmountRequest` | HTTP Response | `TransactionService` |
| AuthService | `AppDbContext.Users` | `AppDbContext.Users` | `JwtConfiguration`, BCrypt |
| AccountService | `AppDbContext.Accounts`, `Transactions` | `AppDbContext.Accounts` | — |
| TransactionService | `AppDbContext.Accounts`, `Transactions` | `AppDbContext.Transactions` | — |
| JwtConfiguration | `IConfiguration` | — | — |
| AppDbContext | SQLite file | SQLite file | EF Core runtime |
| Models | — | — | — |
| DTOs | — | — | — |

---

## 4. Flujos de Datos Internos

### Flujo: Registro de usuario

```
POST /auth/register
  → JWT Middleware (sin validacion — ruta publica)
  → AuthEndpoints.MapPost("/register")
      → AuthService.RegisterAsync(email, password)
          → AppDbContext.Users.AnyAsync()       [lectura — unicidad]
          → BCrypt.HashPassword(password)        [CPU — hashing]
          → AppDbContext.Users.Add(user)
          → AppDbContext.SaveChangesAsync()      [escritura SQLite]
          → AuthService.CreateToken(user)
              → JwtConfiguration.GetKey/Issuer/Audience
              → JwtSecurityTokenHandler.WriteToken()
      ← AuthResponse { token, email }
  ← 200 OK { token, email }
```

### Flujo: Retiro de fondos

```
POST /accounts/{id}/withdraw
  → JWT Middleware — valida Bearer token → ClaimsPrincipal
  → TransactionEndpoints.MapPost("/withdraw")
      → extrae userId de ClaimTypes.NameIdentifier
      → TransactionService.WithdrawAsync(accountId, userId, amount)
          → AppDbContext.Accounts (Include Transactions)
              .SingleOrDefaultAsync(a => a.Id == id && a.UserId == userId)
          → balance = transactions.Sum(t => t.Amount)
          → si amount > balance → return Error "Insufficient funds"
          → new Transaction { Type="Withdrawal", Amount=-amount }
          → AppDbContext.Transactions.Add(transaction)
          → AppDbContext.SaveChangesAsync()
      ← TransactionResponse
  ← 200 OK TransactionResponse | 400 ProblemDetails
```

---

## 5. Patrones Aplicados

| Patron | Evidencia | Descripcion |
|---|---|---|
| **Minimal API + Extension Methods** | `AuthEndpoints.MapAuthEndpoints(this IEndpointRouteBuilder)` | Organizacion de rutas sin controladores. Cada archivo de endpoints declara su propio `MapGroup` mediante un extension method sobre `IEndpointRouteBuilder`. |
| **Composition Root** | `Program.cs` — toda la configuracion de DI | Un unico punto de ensamblaje del grafo de dependencias, consistente con las guias de ASP.NET Core. |
| **DTO Pattern** | `DTOs/` con `record` types | Desacopla el contrato publico de la API de las entidades de dominio. Evita exponer `PasswordHash` u otras propiedades internas. |
| **Layered Architecture** | Separacion fisica en `Endpoints → Services → Data → Models` | Cada capa solo conoce la inmediatamente inferior. Los endpoints no tocan `DbContext` directamente. |
| **Scoped Services** | `AddScoped<AuthService/AccountService/TransactionService>` | Lifetime de servicio por request HTTP — alineado con el lifetime de `DbContext` en ASP.NET Core. |
| **Primary Constructor (C# 12)** | `AppDbContext(DbContextOptions<AppDbContext> options)`, `AuthService(AppDbContext, IConfiguration)` | Inyeccion de dependencias concisa sin boilerplate de campos privados. |
