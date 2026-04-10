# context.md — SavingsApp

> Generated: 2026-04-09

---

## 1. Tipo de sistema

Aplicacion web full-stack de tipo monorepo con dos proyectos independientes:

- **Backend**: API RESTful (ASP.NET Core, Minimal APIs, .NET 9)
- **Frontend**: Aplicacion web con App Router (Next.js 15, React 19, TypeScript)

---

## 2. Dominio de negocio

**Gestion de finanzas personales / Ahorro bancario.**

Permite a usuarios registrados administrar cuentas bancarias propias (Checking / Savings), realizar depositos y retiros, y consultar el historial de transacciones con saldo calculado dinamicamente.

---

## 3. Entry points

| Proyecto | Archivo | Descripcion |
|---|---|---|
| Backend | `SavingsApp.Api/Program.cs` | Arranque del servidor, configuracion de DI, middleware, migraciones, seed de datos y mapeo de endpoints |
| Frontend | `SavingsApp.Web/app/layout.tsx` | Layout raiz de la app Next.js |
| Frontend | `SavingsApp.Web/app/page.tsx` | Pagina raiz — redirige a `/dashboard` |

**Puertos por defecto:**
- Backend: `5000`
- Frontend: `3000`

---

## 4. Modulos principales

### Backend (`SavingsApp.Api`)

| Modulo / Namespace | Responsabilidad |
|---|---|
| `Models` | Entidades de dominio: `User`, `Account`, `Transaction` |
| `Data` | `AppDbContext` — contexto EF Core sobre SQLite |
| `Endpoints` | Handlers de rutas: `AuthEndpoints`, `AccountEndpoints`, `TransactionEndpoints` |
| `Services` | Logica de negocio: `AuthService`, `AccountService`, `TransactionService` |
| `DTOs` | Objetos de transferencia para requests y responses de la API |
| `Security` | `JwtConfiguration` — configuracion y generacion de tokens JWT |

### Frontend (`SavingsApp.Web`)

| Modulo / Directorio | Responsabilidad |
|---|---|
| `app/(auth)/login` | Pagina de inicio de sesion |
| `app/(auth)/register` | Pagina de registro de usuario |
| `app/dashboard` | Vista principal con listado de cuentas del usuario |
| `app/accounts/[id]` | Vista de detalle de cuenta con transacciones |
| `components/` | Componentes React reutilizables: `AccountCard`, `DepositWithdrawForm`, `TransactionList` |
| `lib/auth.ts` | Gestion del token JWT en `localStorage` |
| `lib/api.ts` | Cliente HTTP tipado para consumir la API backend |

---

## 5. Flujo general del sistema

### Autenticacion

1. El usuario accede a `/login` o `/register`.
2. El frontend llama a `POST /auth/login` o `POST /auth/register`.
3. El backend valida credenciales, hashea la contrasena con BCrypt y devuelve un JWT (validez: 8 horas).
4. El token se almacena en `localStorage` bajo la clave `savings_app_token`.
5. El usuario es redirigido a `/dashboard`.

### Gestion de cuentas

1. `/dashboard` es una ruta protegida — redirige a login si no hay token.
2. Se obtiene la lista de cuentas del usuario via `GET /accounts`.
3. El usuario puede crear una nueva cuenta con `POST /accounts`.
4. Al seleccionar una cuenta, navega a `/accounts/{id}`.

### Operaciones sobre una cuenta

1. Se obtienen los detalles de la cuenta (`GET /accounts/{id}`) y sus transacciones (`GET /accounts/{id}/transactions`).
2. El saldo se calcula como la suma de todos los importes de transacciones (depositos positivos, retiros negativos).
3. El usuario puede depositar fondos (`POST /accounts/{id}/deposit`) o retirar (`POST /accounts/{id}/withdraw`).
4. Las transacciones se listan paginadas, ordenadas por fecha descendente.
5. Validacion backend: no se permite un retiro que supere el saldo disponible.

### Seguridad

- Endpoints protegidos requieren el header `Authorization: Bearer <token>`.
- CORS restringido al origen configurado.
- Las contrasenas nunca se almacenan en texto plano.

---

## 6. Suposiciones explicitas

Las siguientes afirmaciones se infieren del codigo fuente dado que no existe documentacion adicional que las confirme:

| # | Suposicion | Evidencia |
|---|---|---|
| 1 | El entorno de produccion no esta definido en el repositorio; solo existe configuracion para desarrollo local. | No hay archivos `docker-compose`, CI/CD, ni variables de entorno de produccion comprometidas. |
| 2 | La base de datos SQLite (`savingsapp.db`) es la unica fuente de persistencia. No hay indicios de migraciones gestionadas (se usa `EnsureCreatedAsync`). | `Program.cs` — `EnsureCreatedAsync()` en lugar de `MigrateAsync()`. |
| 3 | La autenticacion es exclusivamente por email/contrasena. No hay OAuth, MFA ni sesiones. | `AuthService.cs` y endpoints de auth. |
| 4 | No existe soporte multi-divisa real: el campo `Currency` se almacena pero no se usa en calculos. | Modelos y logica de `TransactionService`. |
| 5 | El usuario demo (`demo@example.com` / `demo1234`) se inserta en cada arranque si no existe. | Seed en `Program.cs`. |
| 6 | No hay roles de usuario ni perfiles de administrador. Todos los usuarios autenticados tienen el mismo nivel de acceso sobre sus propios recursos. | UNKNOWN — no se encontro evidencia de sistema de roles. |
| 7 | El despliegue esperado es en una sola maquina (frontend y backend separados pero en el mismo host). | UNKNOWN — sin infraestructura definida. |
