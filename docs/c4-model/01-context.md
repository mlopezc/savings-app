# C4 Model — Level 1: Context Diagram

> Generated: 2026-04-09  
> Proyecto: SavingsApp  
> Evidence source: `Program.cs`, `lib/api.ts`, `lib/auth.ts`, `globals.css`, `package.json`, `SavingsApp.Api.csproj`, `README.md`

---

## 1. Diagrama C4 — Contexto del Sistema

```plantuml
@startuml C4-Context-SavingsApp

!include https://raw.githubusercontent.com/plantuml-stdlib/C4-PlantUML/master/C4_Context.puml

LAYOUT_TOP_DOWN()
LAYOUT_WITH_LEGEND()

title C4 Context Diagram — SavingsApp

' ─── Personas ───────────────────────────────────────────────────────────────

Person(anonymous_user, "Usuario Anonimo", "Persona sin cuenta. Puede registrarse\no iniciar sesion para acceder al sistema.")

Person(authenticated_user, "Usuario Autenticado", "Persona con cuenta registrada.\nGestiona cuentas bancarias propias,\nrealiza depositos, retiros y consulta\nsu historial de transacciones.")

' ─── Sistema principal ──────────────────────────────────────────────────────

System(savings_app, "SavingsApp", "Aplicacion web de gestion de finanzas\npersonales. Permite registrar cuentas\n(Checking / Savings), operar sobre ellas\ny consultar el historial de movimientos.")

' ─── Sistemas externos ──────────────────────────────────────────────────────

System_Ext(google_fonts, "Google Fonts CDN", "Servicio de fuentes tipograficas.\nProvee la fuente Manrope utilizada\nen la interfaz de usuario.")

' ─── Relaciones ─────────────────────────────────────────────────────────────

Rel(anonymous_user, savings_app, "Se registra o inicia sesion", "HTTPS / JSON")
Rel(authenticated_user, savings_app, "Gestiona cuentas y transacciones", "HTTPS / JSON")
Rel(savings_app, google_fonts, "Carga la fuente Manrope al abrir la app", "HTTPS / CSS @import")

@enduml
```

---

## 2. Descripcion del Sistema y sus Limites

### Sistema principal: **SavingsApp**

SavingsApp es una aplicacion web de gestion de finanzas personales de **un unico propietario por sesion**. El sistema abarca dos componentes internos que, a nivel C4 L1, se tratan como una caja negra:

- **Frontend** (`SavingsApp.Web`): interfaz React/Next.js que el usuario consume desde el navegador.
- **Backend** (`SavingsApp.Api`): API RESTful ASP.NET Core que procesa las operaciones y persiste los datos.

**Limites del sistema:**

| Dentro del sistema | Fuera del sistema |
|---|---|
| Autenticacion con JWT (registro, login, tokens) | Proveedor de identidad externo (no existe — Assumption: no previsto) |
| Gestion de cuentas (Checking / Savings) | Pasarela de pagos (no existe — Not found) |
| Operaciones de deposito y retiro | Servicio de notificaciones / email (no existe — Not found) |
| Historial de transacciones paginado | Servicio de analitica / telemetria (no existe — Not found) |
| Persistencia en SQLite embebido | Base de datos externa / cloud (no existe — Not found) |
| Render de la interfaz de usuario | Google Fonts CDN (externo — evidencia directa) |

El sistema **no se integra con servicios financieros reales** (bancos, PSD2, open banking). Las operaciones de deposito y retiro son registros contables internos sin movimiento real de dinero.

---

## 3. Tabla de Actores Externos

| Actor | Tipo | Descripcion | Evidencia |
|---|---|---|---|
| **Usuario Anonimo** | `Person` | Persona que accede al sistema sin sesion activa. Puede navegar a `/login` o `/register`. No tiene acceso a cuentas ni transacciones. | Rutas `app/(auth)/login/page.tsx`, `app/(auth)/register/page.tsx`; logica de redireccion si `isAuthenticated()` en `login/page.tsx:16` |
| **Usuario Autenticado** | `Person` | Persona con cuenta en el sistema y token JWT valido almacenado en `localStorage`. Puede crear cuentas, depositar, retirar y consultar transacciones. El sistema soporta multiples cuentas por usuario. | `lib/auth.ts` — `isAuthenticated()`; endpoints `GET /accounts`, `POST /accounts`, `POST /accounts/{id}/deposit`, `POST /accounts/{id}/withdraw` en `AccountEndpoints.cs`, `TransactionEndpoints.cs` |

> **Nota:** No existe distincion de roles (admin vs. usuario estandar). Todos los usuarios autenticados tienen el mismo nivel de privilegio sobre sus propios recursos.  
> **Evidencia:** `docs/context.md` — suposicion explicitada: *"No hay roles de usuario ni perfiles de administrador."*

---

## 4. Tabla de Sistemas Externos

| Sistema Externo | Tipo de interaccion | Proposito | Evidencia | Clasificacion |
|---|---|---|---|---|
| **Google Fonts CDN** (`fonts.googleapis.com`) | Saliente — peticion HTTP del navegador al cargar la app | Provee la familia tipografica **Manrope** (pesos 400–800) usada como fuente `sans` principal en toda la interfaz. | `app/globals.css:1` — `@import url("https://fonts.googleapis.com/css2?family=Manrope:wght@400;500;600;700;800&display=swap")` ; `tailwind.config.ts` — `fontFamily: { sans: ["Manrope", ...] }` | **Confirmado** |

### Sistemas NO encontrados (relevantes por ausencia)

| Sistema | Estado | Implicacion |
|---|---|---|
| Proveedor OAuth / SSO | **Not found** | La autenticacion es exclusivamente por email + contrasena con BCrypt |
| Servicio de email (SMTP, SendGrid, etc.) | **Not found** | No hay recuperacion de contrasena, verificacion de cuenta ni notificaciones |
| Pasarela de pagos (Stripe, PayPal, etc.) | **Not found** | Los depositos/retiros son registros internos sin dinero real |
| Servicio de analitica (Google Analytics, Mixpanel) | **Not found** | No hay tracking de eventos de usuario |
| Sistema de logging / APM externo (Sentry, Datadog) | **Not found** | Solo logging interno de ASP.NET Core (si existe) |
| Base de datos cloud / externa | **Not found** | Unica fuente de datos: SQLite embebido `savingsapp.db` |

---

## 5. Explicacion de Relaciones del Diagrama

### Relacion 1 — Usuario Anonimo → SavingsApp

```
Usuario Anonimo ──[Se registra o inicia sesion / HTTPS / JSON]──► SavingsApp
```

| Campo | Detalle |
|---|---|
| **Direccion** | Entrante al sistema |
| **Protocolo** | HTTPS (HTTP en dev) / JSON |
| **Operaciones** | `POST /auth/register`, `POST /auth/login` |
| **Resultado** | El sistema devuelve un JWT Bearer token (`AuthResponse.token`) y el email del usuario |
| **Evidencia** | `Endpoints/AuthEndpoints.cs` — grupos de rutas `/auth/register` y `/auth/login`; `app/(auth)/login/page.tsx:26-33` — `apiFetch<AuthResponse>("/auth/login", ...)` |
| **Postcondicion** | El token se almacena en `localStorage` y el usuario pasa a ser un Usuario Autenticado |

---

### Relacion 2 — Usuario Autenticado → SavingsApp

```
Usuario Autenticado ──[Gestiona cuentas y transacciones / HTTPS / JSON]──► SavingsApp
```

| Campo | Detalle |
|---|---|
| **Direccion** | Entrante al sistema |
| **Protocolo** | HTTPS (HTTP en dev) / JSON con header `Authorization: Bearer <token>` |
| **Operaciones** | `GET /accounts`, `POST /accounts`, `GET /accounts/{id}`, `GET /accounts/{id}/transactions`, `POST /accounts/{id}/deposit`, `POST /accounts/{id}/withdraw` |
| **Resultado** | Listado de cuentas con saldo calculado, historial de transacciones paginado, confirmacion de operaciones |
| **Evidencia** | `Endpoints/AccountEndpoints.cs`, `Endpoints/TransactionEndpoints.cs`; `lib/api.ts:50-53` — inyeccion del header `Authorization` en `apiFetch` |
| **Control de acceso** | El backend extrae el `userId` del claim `ClaimTypes.NameIdentifier` del JWT y filtra los recursos del usuario. Un usuario no puede acceder a cuentas de otro. |

---

### Relacion 3 — SavingsApp → Google Fonts CDN

```
SavingsApp ──[Carga la fuente Manrope al abrir la app / HTTPS / CSS @import]──► Google Fonts CDN
```

| Campo | Detalle |
|---|---|
| **Direccion** | Saliente desde el sistema |
| **Protocolo** | HTTPS / peticion de hoja de estilos CSS y archivos de fuente WOFF2 |
| **Cuando ocurre** | En cada carga inicial de la aplicacion en el navegador (SSR o CSR) |
| **Impacto si falla** | La interfaz usa el fallback `ui-sans-serif, system-ui` definido en `tailwind.config.ts`. La app sigue siendo funcional. |
| **Evidencia** | `app/globals.css:1` — `@import url("https://fonts.googleapis.com/css2?family=Manrope:wght@400;500;600;700;800&display=swap")` |
| **Consideracion** | Esta dependencia implica una peticion de red a un dominio de Google en cada carga. En entornos sin acceso a internet (air-gapped) o con CSP estricto requerira alojar la fuente localmente. |
