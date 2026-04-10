# C4 Model — Level 3: Components — Web Application (`SavingsApp.Web`)

> Generated: 2026-04-09  
> Contenedor: `SavingsApp.Web` — Next.js 15 / React 19 / TypeScript 5.7  
> Evidence source: `app/layout.tsx`, `app/page.tsx`, `app/(auth)/login/page.tsx`, `app/(auth)/register/page.tsx`, `app/dashboard/page.tsx`, `app/accounts/[id]/page.tsx`, `components/AccountCard.tsx`, `components/DepositWithdrawForm.tsx`, `components/TransactionList.tsx`, `lib/api.ts`, `lib/auth.ts`, `app/globals.css`, `tailwind.config.ts`, `next.config.ts`

---

## 1. Diagrama C4 — Componentes del Frontend

```plantuml
@startuml C4-Component-Frontend-SavingsApp

!include https://raw.githubusercontent.com/plantuml-stdlib/C4-PlantUML/master/C4_Component.puml

LAYOUT_TOP_DOWN()
LAYOUT_WITH_LEGEND()

title C4 Component Diagram — SavingsApp.Web (Web Application)

' ─── Actor externo ──────────────────────────────────────────────────────────

Person(user, "Usuario", "Interactua con la app\ndesde el navegador.")

' ─── Contenedor: Web Application ────────────────────────────────────────────

Container_Boundary(web, "SavingsApp.Web — Next.js 15 Web Application") {

  ' -- Capa: Layout / Bootstrap --
  Component(root_layout, "RootLayout\n(app/layout.tsx)", "Next.js / React\nServer Component", "Layout raiz de la aplicacion.\nDefine <html> y <body>.\nDeclara metadata global (titulo,\ndescripcion). Importa globals.css\ny la fuente Manrope via CSS @import.")

  ' -- Capa: Paginas --
  Component(home_page, "HomePage\n(app/page.tsx)", "Next.js\nServer Component", "Punto de entrada de la app.\nEjecuta redirect() a /dashboard\nen el servidor. Sin render propio.")

  Component(login_page, "LoginPage\n(app/(auth)/login/page.tsx)", "Next.js / React\nClient Component (\"use client\")", "Formulario de inicio de sesion.\nRedirige a /dashboard si hay token.\nLlama POST /auth/login.\nAlmacena JWT y navega a /dashboard.")

  Component(register_page, "RegisterPage\n(app/(auth)/register/page.tsx)", "Next.js / React\nClient Component (\"use client\")", "Formulario de registro de usuario.\nLlama POST /auth/register.\nAlmacena JWT y navega a /dashboard.")

  Component(dashboard_page, "DashboardPage\n(app/dashboard/page.tsx)", "Next.js / React\nClient Component (\"use client\")", "Vista principal autenticada.\nRedirige a /login si no hay token.\nCarga lista de cuentas via GET /accounts.\nPermite crear nuevas cuentas.\nRenderiza AccountCard por cada cuenta.")

  Component(account_detail_page, "AccountDetailPage\n(app/accounts/[id]/page.tsx)", "Next.js / React\nClient Component (\"use client\")", "Vista de detalle de una cuenta.\nRedirige a /login si no hay token.\nCarga cuenta y transacciones.\nRenderiza DepositWithdrawForm\ny TransactionList.")

  ' -- Capa: Componentes reutilizables --
  Component(account_card, "AccountCard\n(components/AccountCard.tsx)", "React / Client Component\n(\"use client\")", "Tarjeta de cuenta con nombre,\ntipo, moneda y saldo.\nNavega a /accounts/{id} al hacer click.\nUsa Tailwind con hover effect.")

  Component(deposit_withdraw_form, "DepositWithdrawForm\n(components/DepositWithdrawForm.tsx)", "React / Client Component\n(\"use client\")", "Formulario de deposito o retiro.\nRecibe accountId y onSuccess callback.\nLlama POST /deposit o /withdraw.\nMuestra errores de la API inline.")

  Component(transaction_list, "TransactionList\n(components/TransactionList.tsx)", "React / Client Component\n(\"use client\")", "Lista paginada de transacciones.\nMuestra tipo, importe, descripcion\ny fecha de cada movimiento.\nColorea segun tipo: deposito/retiro.")

  ' -- Capa: Libreria / Infraestructura --
  Component(api_client, "API Client\n(lib/api.ts)", "TypeScript / Fetch API", "Funcion generica apiFetch<T>.\nInyecta Content-Type: application/json.\nInyecta Bearer token si disponible.\nLanza ApiError con status HTTP\ncuando response.ok es false.\nDefine tipos: Account, Transaction,\nPagedTransactions, AuthResponse.")

  Component(auth_store, "Auth Store\n(lib/auth.ts)", "TypeScript / localStorage", "Gestiona el JWT en localStorage\nbajo la clave 'savings_app_token'.\nFunciones: getToken, setToken,\nclearToken, isAuthenticated.\nGuard SSR: comprueba typeof window.")

}

' ─── Sistemas externos ──────────────────────────────────────────────────────

Container(api_app, "REST API", "ASP.NET Core 9", "Backend que expone\nendpoints HTTP/JSON.")

System_Ext(google_fonts, "Google Fonts CDN", "Provee la fuente Manrope\nvia HTTPS / CSS.")

' ─── Relaciones ─────────────────────────────────────────────────────────────

' Usuario → Paginas
Rel(user, root_layout, "Toda navegacion pasa por el layout", "HTTPS / HTML")
Rel(user, login_page, "Accede a /login", "HTTPS / HTML+JS")
Rel(user, register_page, "Accede a /register", "HTTPS / HTML+JS")
Rel(user, dashboard_page, "Accede a /dashboard", "HTTPS / HTML+JS")
Rel(user, account_detail_page, "Accede a /accounts/{id}", "HTTPS / HTML+JS")

' Layout wraps pages
Rel(root_layout, home_page, "Envuelve como children", "React tree")
Rel(root_layout, login_page, "Envuelve como children", "React tree")
Rel(root_layout, dashboard_page, "Envuelve como children", "React tree")
Rel(root_layout, account_detail_page, "Envuelve como children", "React tree")

' HomePage redirect
Rel(home_page, dashboard_page, "redirect() al servidor", "Next.js server redirect")

' Pages → Components
Rel(dashboard_page, account_card, "Renderiza uno por cuenta", "React props: Account")
Rel(account_detail_page, deposit_withdraw_form, "Renderiza con accountId", "React props: accountId, onSuccess")
Rel(account_detail_page, transaction_list, "Renderiza con transacciones", "React props: PagedTransactions")

' Pages → API Client
Rel(login_page, api_client, "apiFetch POST /auth/login", "TypeScript call")
Rel(register_page, api_client, "apiFetch POST /auth/register", "TypeScript call")
Rel(dashboard_page, api_client, "apiFetch GET /accounts\napiFetch POST /accounts", "TypeScript call")
Rel(account_detail_page, api_client, "apiFetch GET /accounts/{id}\napiFetch GET /accounts/{id}/transactions", "TypeScript call")
Rel(deposit_withdraw_form, api_client, "apiFetch POST /deposit o /withdraw", "TypeScript call")

' Pages → Auth Store
Rel(login_page, auth_store, "setToken() tras login exitoso\nisAuthenticated() en mount", "TypeScript call")
Rel(register_page, auth_store, "setToken() tras registro exitoso", "TypeScript call")
Rel(dashboard_page, auth_store, "isAuthenticated() — guard de ruta", "TypeScript call")
Rel(account_detail_page, auth_store, "isAuthenticated() — guard de ruta", "TypeScript call")

' API Client → Auth Store
Rel(api_client, auth_store, "getToken() para inyectar\nBearer en cada peticion", "TypeScript call")

' API Client → REST API
Rel(api_client, api_app, "Peticiones HTTP con JSON\ny Bearer JWT", "HTTP / JSON")

' Layout → Google Fonts
Rel(root_layout, google_fonts, "Carga Manrope via @import CSS", "HTTPS / CSS")

@enduml
```

---

## 2. Descripcion de cada Componente

### RootLayout (`app/layout.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Server Component (sin `"use client"`) |
| **Renderizado** | Servidor — genera el HTML base en cada peticion o en build |

Define el shell HTML (`<html lang="en">`, `<body>`) que envuelve todas las paginas. Declara `metadata` global con `Metadata` de Next.js. Importa `globals.css` que contiene el `@import` de Google Fonts y las directivas `@tailwind base/components/utilities`. No tiene estado ni efectos de cliente.

---

### HomePage (`app/page.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Server Component |
| **Comportamiento** | Llama `redirect("/dashboard")` de `next/navigation` — la redireccion ocurre en el servidor antes de enviar cualquier HTML al cliente |

Sin render propio. Actua como alias de `/` hacia `/dashboard`.

---

### LoginPage (`app/(auth)/login/page.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Client Component (`"use client"`) |
| **Estado local** | `email`, `password`, `error`, `submitting` — gestionados con `useState` |

Flujo de autenticacion:
1. `useEffect` — si `isAuthenticated()` al montar, redirige a `/dashboard` (evita que usuarios ya logueados accedan a la pantalla de login).
2. `handleSubmit` — llama `apiFetch<AuthResponse>("/auth/login", { skipAuth: true })`, guarda el token con `setToken()` y navega a `/dashboard`.
3. Errores `ApiError` se muestran inline. El campo email viene pre-rellenado con `demo@example.com`.

---

### RegisterPage (`app/(auth)/register/page.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Client Component (`"use client"`) |
| **Comportamiento** | Analogo a `LoginPage` pero llama a `/auth/register` |

---

### DashboardPage (`app/dashboard/page.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Client Component (`"use client"`) |
| **Guard de ruta** | `useEffect` — si `!isAuthenticated()` redirige a `/login` |
| **Estado local** | Lista de `Account[]`, estado de carga, formulario de nueva cuenta |

Carga `GET /accounts` al montar. Muestra un `AccountCard` por cada cuenta. Incluye formulario inline para crear nueva cuenta con `POST /accounts`. Actualiza la lista localmente tras una creacion exitosa sin recargar la pagina.

---

### AccountDetailPage (`app/accounts/[id]/page.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Client Component (`"use client"`) |
| **Parametro dinamico** | `id` de la URL via `useParams()` (Assumption — patron estandar de App Router) |
| **Guard de ruta** | `useEffect` — si `!isAuthenticated()` redirige a `/login` |

Carga en paralelo `GET /accounts/{id}` y `GET /accounts/{id}/transactions`. Renderiza `DepositWithdrawForm` con `onSuccess` que recarga los datos de la cuenta. Renderiza `TransactionList` con el resultado paginado.

---

### AccountCard (`components/AccountCard.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Client Component (`"use client"`) |
| **Props** | `account: Account` (tipo de `lib/api.ts`) |

Renderiza tipo de cuenta, nombre, moneda y saldo formateado (`toFixed(2)`). Es un `<Link>` de Next.js que navega a `/accounts/{account.id}`. Aplica efectos hover con Tailwind (`hover:-translate-y-1`, `hover:border-lake`).

---

### DepositWithdrawForm (`components/DepositWithdrawForm.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Client Component (`"use client"`) |
| **Props** | `accountId: string`, `onSuccess: () => void` |

Contiene selector de tipo de operacion (deposito / retiro), campo de importe y descripcion opcional. Llama al endpoint correspondiente segun el tipo seleccionado. Invoca `onSuccess` tras una operacion exitosa para que la pagina padre recargue el saldo.

---

### TransactionList (`components/TransactionList.tsx`)

| Campo | Detalle |
|---|---|
| **Tipo** | Client Component (`"use client"`) |
| **Props** | `PagedTransactions` (tipo de `lib/api.ts`) |

Renderiza una tabla o lista de transacciones con tipo, importe (coloreado — verde deposito, rojo retiro), descripcion y fecha formateada. Muestra informacion de paginacion (`page`, `pageSize`, `totalCount`).

---

### API Client (`lib/api.ts`)

| Campo | Detalle |
|---|---|
| **Tipo** | Modulo TypeScript puro — sin estado global |
| **Funcion principal** | `apiFetch<T>(path, options): Promise<T>` |
| **Base URL** | `process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000"` |

Comportamiento de `apiFetch`:
- Siempre inyecta `Content-Type: application/json`
- Si `!options.skipAuth` y hay token, inyecta `Authorization: Bearer <token>`
- Si `response.status === 204` devuelve `undefined as T`
- Si `!response.ok` lanza `ApiError(detail ?? title, status)` parseando `ProblemDetails`

Tipos exportados: `Account`, `Transaction`, `PagedTransactions`, `AuthResponse`, `ApiError`.

---

### Auth Store (`lib/auth.ts`)

| Campo | Detalle |
|---|---|
| **Tipo** | Modulo TypeScript — funciones puras sobre `localStorage` |
| **Clave de almacenamiento** | `"savings_app_token"` |
| **Guard SSR** | `if (typeof window === "undefined") return null` — evita errores en Server Components |

| Funcion | Accion |
|---|---|
| `getToken()` | Lee el JWT de `localStorage` |
| `setToken(token)` | Escribe el JWT en `localStorage` |
| `clearToken()` | Elimina el JWT de `localStorage` |
| `isAuthenticated()` | Devuelve `Boolean(getToken())` |

---

## 3. Tabla de Responsabilidades

| Componente | Lee de | Escribe en | Llama a |
|---|---|---|---|
| RootLayout | — | DOM (`<html>`, `<body>`) | Google Fonts (CSS import) |
| HomePage | — | — | `redirect()` de Next.js |
| LoginPage | `auth_store.isAuthenticated()` | `auth_store.setToken()` | `api_client.apiFetch` |
| RegisterPage | — | `auth_store.setToken()` | `api_client.apiFetch` |
| DashboardPage | `auth_store.isAuthenticated()` | Estado local React | `api_client.apiFetch`, `AccountCard` |
| AccountDetailPage | `auth_store.isAuthenticated()` | Estado local React | `api_client.apiFetch`, `DepositWithdrawForm`, `TransactionList` |
| AccountCard | Props `Account` | — | `next/link` (navegacion) |
| DepositWithdrawForm | Props `accountId`, `onSuccess` | — | `api_client.apiFetch`, `onSuccess()` |
| TransactionList | Props `PagedTransactions` | — | — |
| API Client | `auth_store.getToken()`, `NEXT_PUBLIC_API_BASE_URL` | — | `fetch()` (Fetch API nativa) |
| Auth Store | `localStorage` | `localStorage` | — |

---

## 4. Flujos de Datos Internos

### Flujo: Login y acceso al dashboard

```
Usuario introduce email/password en LoginPage
  → handleSubmit()
  → isAuthenticated() [auth_store] — si true: redirect /dashboard ya
  → apiFetch<AuthResponse>("/auth/login", { skipAuth: true }) [api_client]
      → fetch("http://localhost:5000/auth/login", { body: JSON })
      ← { token, email }
  → setToken(token) [auth_store → localStorage]
  → router.push("/dashboard")

DashboardPage monta
  → useEffect: isAuthenticated() [auth_store] — si false: redirect /login
  → apiFetch<Account[]>("/accounts") [api_client]
      → getToken() [auth_store] → Authorization: Bearer <jwt>
      → fetch("http://localhost:5000/accounts")
      ← Account[]
  → setState(accounts)
  → render: AccountCard x N
```

### Flujo: Deposito en una cuenta

```
Usuario en AccountDetailPage, rellena DepositWithdrawForm
  → handleSubmit en DepositWithdrawForm
  → apiFetch<TransactionResponse>("/accounts/{id}/deposit", { method: "POST", body }) [api_client]
      → getToken() → Authorization: Bearer <jwt>
      → fetch("http://localhost:5000/accounts/{id}/deposit")
      ← TransactionResponse | ApiError
  → si exito: onSuccess()
      → AccountDetailPage recarga: apiFetch GET /accounts/{id} + /transactions
      → setState(account, transactions)
      → re-render: saldo actualizado + nueva transaccion en TransactionList
```

### Flujo: Guard de ruta (proteccion del cliente)

```
Usuario navega a /dashboard sin token
  → DashboardPage monta
  → useEffect ejecuta: isAuthenticated() → false
  → router.replace("/login")
  → LoginPage visible
```

> **Nota:** La proteccion de rutas es **exclusivamente en cliente** (`useEffect`). No hay middleware de Next.js (`middleware.ts`) que proteja las rutas en el servidor. Existe un breve flash de contenido de la pagina antes de la redireccion si el JS tarda en ejecutarse.

---

## 5. Patrones Aplicados

| Patron | Evidencia | Descripcion |
|---|---|---|
| **App Router + Route Groups** | Directorio `app/(auth)/` | Los parentesis en `(auth)` crean un Route Group que agrupa `/login` y `/register` bajo un segmento de layout sin afectar las URLs publicas. |
| **Server Component por defecto / Client Component opt-in** | `"use client"` solo en componentes con estado o efectos | Todas las paginas interactivas usan `"use client"`. `RootLayout` y `HomePage` son Server Components — sin estado, sin JS de cliente. |
| **Typed API Client (Facade)** | `lib/api.ts` — `apiFetch<T>` con tipos exportados | Centraliza toda la comunicacion HTTP, elimina duplicacion de headers y manejo de errores en cada pagina. |
| **Token Store como modulo** | `lib/auth.ts` — funciones puras sin estado global | Alternativa ligera a un Context o estado global (no se usa Redux, Zustand, ni React Context). El token se lee directamente de `localStorage` cuando se necesita. |
| **Callback prop para sincronizacion de estado** | `DepositWithdrawForm` recibe `onSuccess: () => void` | Patron de elevacion de estado (lifting state up) — el formulario notifica al padre para que recargue los datos sin acoplarse a la logica de carga. |
| **Colocation de tipos con el cliente HTTP** | Tipos `Account`, `Transaction`, etc. definidos en `lib/api.ts` | Los tipos TypeScript estan co-ubicados con el cliente que los produce, evitando un directorio separado de `types/`. |
