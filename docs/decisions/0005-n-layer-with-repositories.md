# ADR-0005 N-layer: Controller → Service → Repository, with Unit of Work (Kiến trúc N-layer)

Status: Accepted, 14/12/2026. Replaces [ADR-0004](0004-layered-backend.md).

## Problem (Vấn đề)

The owner wants the structure most .NET teams in Vietnam use and ask about in interviews: controllers, services, repositories, a generic repository and a unit of work. The business rules (allocation, FIFO, stock locks) must still be testable and correct.

## Decision (Quyết định)

Three projects. Each one references only the one below it.

| Project | Tầng (VI) | Holds |
| --- | --- | --- |
| `ShopStock.API` | Tầng trình bày | Controllers, the exception handler, problem details, OpenAPI, start-up |
| `ShopStock.Services` | Tầng nghiệp vụ | Service interfaces and implementations, DTOs, mapping, business exceptions, pure rules in `Rules/` (e.g. `LandedCostAllocator`) |
| `ShopStock.Repositories` | Tầng truy cập dữ liệu | Entities, `ShopStockDbContext`, table configurations, migrations, `IGenericRepository<T>` / `GenericRepository<T>`, one repository per table, `IUnitOfWork` / `UnitOfWork` |

Rules that keep the pattern honest:

| Rule | Quy tắc (VI) | Why |
| --- | --- | --- |
| Controllers hold no logic and never see entities, only DTOs | Controller không chứa nghiệp vụ, chỉ dùng DTO | Cost fields can then be left out per role (NFR-SEC-05) |
| Services never touch `DbContext`; they use `IUnitOfWork` | Service chỉ đi qua Unit of Work | Services can be unit tested with mocks, no database |
| Pure calculations live in `Services/Rules` as static classes | Phép tính thuần nằm trong `Rules` | Tested without mocks or a database |
| The generic repository has no unbounded `GetAll` and does not hand out `IQueryable` | Repository chung không trả danh sách không giới hạn | Lists are always paged (NFR-PERF-01); queries stay in the data layer |
| Table-specific queries (search, `FOR UPDATE` locks) go in that table's repository | Truy vấn riêng nằm ở repository riêng | The generic repository stays small |
| Only the unit of work saves; one per HTTP request | Chỉ Unit of Work được lưu | All changes of an operation commit together (NFR-REL-01) |
| Operations that lock rows use `ExecuteInTransactionAsync` | Thao tác khóa dòng chạy trong giao dịch | Locks need an explicit transaction (ADR-0001) |
| Database errors are translated in the data layer (`UniqueConstraintException`) | Lỗi CSDL được dịch ở tầng dữ liệu | Npgsql types never leak upwards |

## Alternatives (Các cách khác)

| Option | Cách khác (VI) | Why not |
| --- | --- | --- |
| Four-project layering with a separate Domain (ADR-0004) | 4 tầng có Domain riêng | Cleaner separation, but more indirection than the owner wants to maintain and explain. |
| Services use `DbContext` directly | Service gọi thẳng DbContext | Fewer files, but services can no longer be unit tested without a database, and queries spread everywhere. |
| MediatR / CQRS | MediatR | Not needed at this size; also commercial since 2025. |

## Consequences (Hệ quả)

- Known criticism, and the answer to give in an interview: EF Core's `DbContext` already is a unit of work and each `DbSet` already is a repository. The wrapper is kept on purpose. It gives services a boundary that is easy to mock in tests, keeps every query and every database error translation in one layer, and matches what most teams expect.
- Cost: more files per table (interface + repository + registration in the unit of work).
- Entities live in the Repositories project, and DTOs reuse their enums (e.g. `WarehouseType`). Accepted for a three-layer design.
