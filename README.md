# StockDamage

Stock damage entry application with a .NET 8 Web API backend and a simple HTML/jQuery frontend UI.

## Repo structure

- `Backend/` — .NET solution
  - `StockDamage.sln` — solution file
  - `StockDamage.API/` — ASP.NET Core Web API (Swagger enabled in Development)
    - `Program.cs` — service registration + middleware pipeline
    - `appsettings.json` — connection string + Serilog configuration
  - `StockDamage.Application/` — application layer (interfaces, DTOs, validations)
  - `StockDamage.Domain/` — domain layer
  - `StockDamage.Infrastructure/` — infrastructure layer (persistence/repositories)
- `Frontend/StockDamageUI/` — static frontend (Bootstrap + jQuery)
  - `stock-damage.html`
  - `stock-damage.js`
  - `stock-damage.css`

## Tech stack

### Backend

- .NET 8 (`net8.0`)
- ASP.NET Core Web API
- Swagger/Swashbuckle
- Repository DI registrations in [`Backend/StockDamage.API/Program.cs`](Backend/StockDamage.API/Program.cs)
  - `IStockDamageRepository -> StockDamageRepository`
  - `IDropdownRepository -> DropdownRepository`

### Frontend

- Static HTML
- Bootstrap 5
- Bootstrap Icons
- jQuery 3.7

## Prerequisites

- .NET SDK 8.x
- SQL Server (based on `DefaultConnection` in `appsettings.json`)
- (Optional) VS Code + C# extension

## Configuration

### Connection string (SQL Server)

Backend connection string is in:

- [`Backend/StockDamage.API/appsettings.json`](Backend/StockDamage.API/appsettings.json) under `ConnectionStrings:DefaultConnection`

> Security note: avoid committing real passwords. Prefer environment variables or User Secrets for local dev.

Example (preferred via environment variable):

- `ConnectionStrings__DefaultConnection="Server=localhost;Database=StockDamageDB;User Id=sa;Password=***;TrustServerCertificate=True;"`

### CORS

CORS is configured as `AllowAll` in [`Backend/StockDamage.API/Program.cs`](Backend/StockDamage.API/Program.cs):

- `AllowAnyOrigin()`
- `AllowAnyMethod()`
- `AllowAnyHeader()`

## Running the backend

From the repo root:

```bash
dotnet restore Backend/StockDamage.sln
dotnet build Backend/StockDamage.sln
dotnet run --project Backend/StockDamage.API/StockDamage.API.csproj
```

By default (per [`Backend/StockDamage.API/Properties/launchSettings.json`](Backend/StockDamage.API/Properties/launchSettings.json)):

- HTTP: `http://localhost:5236`
- Swagger (Development): `http://localhost:5236/swagger`

## Running the frontend

The frontend is static and calls the API at:

- `API_BASE = "http://localhost:5236/api"` in [`Frontend/StockDamageUI/stock-damage.js`](Frontend/StockDamageUI/stock-damage.js)

Options:

1. Open `Frontend/StockDamageUI/stock-damage.html` directly in a browser (works for basic usage).
2. Use a local static server (recommended), e.g. VS Code “Live Server”, then browse to the served URL.

## Notes / TODOs

- `Serilog` settings exist in [`Backend/StockDamage.API/appsettings.json`](Backend/StockDamage.API/appsettings.json), but the logger wiring is not shown in [`Backend/StockDamage.API/Program.cs`](Backend/StockDamage.API/Program.cs). If logging to file/console is expected, add Serilog bootstrap configuration in `Program.cs`.
- API routes/controllers live under `Backend/StockDamage.API/Controllers/` (not documented here yet). Use Swagger to discover endpoints.

## Development

Common commands:

```bash
dotnet clean Backend/StockDamage.sln
dotnet build Backend/StockDamage.sln
dotnet test Backend/StockDamage.sln
```


