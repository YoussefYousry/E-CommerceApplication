# E-Commerce REST API

This solution delivers a localized, layered ASP.NET Core 9 REST API for managing products, customers, and orders. It follows the existing architecture (`Domain`, `Application`, `Infrastructure`, `Api`) and relies on Entity Framework Core, FluentValidation, and SQL Server (LocalDB by default).

## Projects

| Project | Responsibility |
| --- | --- |
| `App.Domain` | Entity definitions and constants |
| `App.Application` | DTOs, repository contracts, unit of work, and domain services |
| `App.Infrastructure` | Plain EF Core DbContext (no Identity), configurations, repositories, migrations, and data seeding |
| `App.Dash.Api` | REST endpoints, validation, localization, Swagger |
| `docs/sample-requests.http` | Ready-to-run HTTP samples |

## Getting Started

1. **Prerequisites**
   - .NET 9 SDK
   - SQL Server LocalDB (or update `ConnectionStrings:DefaultConnection`)

2. **Restore & Build**
   ```bash
   dotnet restore
   dotnet build
   ```

3. **Apply Migrations & Seed Products**
   ```bash
   dotnet ef database update -p App.Infrastructure/App.Infrastructure.csproj -s App.Dash.api/App.Api.csproj
   ```
   Seeding runs automatically on startup (`ProductSeeds`).

4. **Run the API**
   ```bash
   dotnet run --project App.Dash.api/App.Api.csproj
   ```
   Swagger UI is available at `/swagger`.

5. **Architecture Notes**
   - The solution no longer depends on ASP.NET Core Identity. `ApplicationDbContext` now inherits `DbContext`, and the schema only contains the e-commerce tables.
   - Controllers delegate all business logic to `App.Application` services (`CustomerService`, `ProductService`, `OrderService`). Each service returns a localized `ResponseModel`, so controllers simply forward status codes.

## API Surface

| Endpoint | Description |
| --- | --- |
| `GET /api/products` | List products |
| `POST /api/products` | Create product (FluentValidation enforced) |
| `GET /api/customers` | List customers |
| `POST /api/customers` | Create customer (unique email, localized validation) |
| `GET /api/customers/{id}` | Customer details |
| `POST /api/orders` | Create pending order with one or more products |
| `GET /api/orders/{id}` | Order summary (id, customer name, status, items count, total) |
| `POST /api/orders/update-status/{id}` | Update order status (supports Delivered, updates product stock) |

Headers:
- `language: en` or `language: ar` controls localization.

## Database Schema & Samples

- EF Core migrations live under `App.Infrastructure/Migrations` (`20251118154309_InitialPlainECommerce` by default; regenerate if schema changes).
- Sample HTTP requests with payloads live in `docs/sample-requests.http`.

## Testing & Verification

Run unit tests (if/when added) with:
```bash
dotnet test
```

For manual verification use the sample HTTP file or Swagger UI. Feel free to extend with unit tests for services/controllers as a bonus task.