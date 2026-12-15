# Backend (ASP.NET Core Web API)

.NET 10 (LTS), EF Core 10, PostgreSQL 18, xUnit v3 + Moq. N-layer architecture, explained in [ADR-0005](../docs/decisions/0005-n-layer-with-repositories.md).

```mermaid
flowchart LR
    C[Controller<br/>ShopStock.API] --> S[Service<br/>ShopStock.Services]
    S --> U[Unit of Work<br/>ShopStock.Repositories]
    U --> R[Repositories<br/>Generic + per table]
    R --> D[(ShopStockDbContext<br/>PostgreSQL)]
```

| Path | Tên (VI) | Contents |
| --- | --- | --- |
| `src/ShopStock.API` | Tầng trình bày | `Controllers/`, `Authorization/` (permission matrix), `Middlewares/` (error → problem details), `Extensions/`, `Program.cs` |
| `src/ShopStock.Services` | Tầng nghiệp vụ | `Interfaces/`, `Implementations/`, `DTOs/`, `Mappings/`, `Exceptions/`, `Rules/` (pure calculations such as RULE-03), `Security/` (tokens) |
| `src/ShopStock.Repositories` | Tầng truy cập dữ liệu | `Entities/`, `Data/` (DbContext, configurations, migrations, seed), `Interfaces/` and `Implementations/` (generic repository, per-table repositories, unit of work) |
| `tests/ShopStock.UnitTests` | Test đơn vị | Rules, and services with a mocked unit of work |
| `tests/ShopStock.IntegrationTests` | Test tích hợp | The real API against a real PostgreSQL test database |

Shared build settings are in `Directory.Build.props` (warnings are errors). Every NuGet version is in `Directory.Packages.props`.

## Adding a table (Thêm một bảng)

1. Entity in `Repositories/Entities`, mapping in `Repositories/Data/Configurations`, `DbSet` in `ShopStockDbContext`. Follow [database/data-dictionary.md](../database/data-dictionary.md).
2. Repository interface + implementation (inherit the generic ones), then expose it on `IUnitOfWork`. A unique index that a user can run into gets its name from `Data/UniqueIndexes.cs`, so the service can say which value was taken.
3. Migration: `dotnet ef migrations add <Name> --project src/ShopStock.Repositories --startup-project src/ShopStock.API --output-dir Data/Migrations`
4. DTOs, service interface + implementation, register the service in `Services/DependencyInjection.cs`.
5. Controller. Every action names a permission: `[Authorize(Policy = Permissions.…)]`. A new permission goes into `API/Authorization/Permissions.cs`, as in the matrix in requirements/02 §15. A test fails if an action has none.
6. Unit tests for the service, integration tests for the endpoint.

## Run locally (Chạy trên máy)

Needs the .NET 10 SDK and PostgreSQL 18 installed on the machine. No Docker ([ADR-0006](../docs/decisions/0006-local-postgresql-without-docker.md)).

One-time setup:

1. Create the app's login. Run in a terminal; `psql` asks for the `postgres` password you chose when installing PostgreSQL:
   ```powershell
   & "C:\Program Files\PostgreSQL\18\bin\psql.exe" -h localhost -U postgres -c "CREATE ROLE shopstock LOGIN CREATEDB PASSWORD '<choose a password>';"
   ```
2. Give the API and the tests their connection strings through user-secrets (stored outside the repo):
   ```bash
   cd backend
   dotnet user-secrets set "ConnectionStrings:ShopStock" "Host=localhost;Port=5432;Database=shopstock;Username=shopstock;Password=<same password>" --project src/ShopStock.API
   dotnet user-secrets set "ConnectionStrings:ShopStockTest" "Host=localhost;Port=5432;Database=shopstock_test;Username=shopstock;Password=<same password>" --project tests/ShopStock.IntegrationTests
   dotnet tool restore
   ```
3. Set the key that signs access tokens (any random text of at least 32 characters) and the first Owner account. The Owner is created only while the database has no users, and must choose a new password at the first sign-in:
   ```bash
   dotnet user-secrets set "Jwt:SigningKey" "<random text, 32+ characters>" --project src/ShopStock.API
   dotnet user-secrets set "FirstOwner:Email" "owner@shopstock.test" --project src/ShopStock.API
   dotnet user-secrets set "FirstOwner:FullName" "Chủ cửa hàng" --project src/ShopStock.API
   dotnet user-secrets set "FirstOwner:TemporaryPassword" "<choose one>" --project src/ShopStock.API
   ```

Every time:

```bash
dotnet run --project src/ShopStock.API --launch-profile http
```

In Development the API creates the `shopstock` database if needed, applies migrations and inserts the seed data.

- Health: <http://localhost:5191/health>
- API docs: <http://localhost:5191/scalar>

Almost every call needs an access token. Get one from `POST /api/auth/login` with `"client": "mobile"` (add `"newPassword"` the first time), then paste `accessToken` into the Bearer field in the API docs.

## Test (Kiểm thử)

```bash
cd backend
dotnet test
```

Integration tests drop and rebuild the `shopstock_test` database at the start of every run. They refuse to run against a database whose name does not end in `_test`.
