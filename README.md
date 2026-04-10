# Savings App

## Backend

```bash
cd SavingsApp.Api
dotnet restore
dotnet run
```

## Frontend

```bash
cd SavingsApp.Web
npm install
npm run dev
```

## Environment Variables

Backend:

```bash
ConnectionStrings__DefaultConnection=Data Source=savingsapp.db
Jwt__Key=super-secret-dev-key-change-me
Jwt__Issuer=SavingsApp.Api
Jwt__Audience=SavingsApp.Web
Frontend__Origin=http://localhost:3000
```

Frontend:

```bash
NEXT_PUBLIC_API_BASE_URL=http://localhost:5000
```
