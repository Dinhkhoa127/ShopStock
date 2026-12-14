# ADR-0004 Four-project layered backend without MediatR or AutoMapper (Backend 4 tầng)

Status: **Superseded** by [ADR-0005](0005-n-layer-with-repositories.md) on 14/12/2026, before any feature was built on it. Kept to show the alternative that was weighed.

## Problem (Vấn đề)

The business rules (allocation, FIFO, status moves, profit) are the valuable part and must be tested without a database or HTTP. The project is built by one person, so the structure must not cost more than it saves.

## Decision (Quyết định)

| Project | Tầng (VI) | Holds | Depends on |
| --- | --- | --- | --- |
| `ShopStock.Domain` | Miền | Entities, statuses, pure rules: `LandedCostAllocator`, `FifoConsumer`, order status moves | Nothing |
| `ShopStock.Application` | Ứng dụng | Use cases as plain services (`PostPurchaseLot`, `ConfirmOrder`), request/response models, validation | Domain |
| `ShopStock.Infrastructure` | Hạ tầng | EF Core `DbContext`, configurations, migrations, row-lock queries, JWT issuing | Application, Domain |
| `ShopStock.Api` | API | Minimal API endpoints, auth policies, problem details, OpenAPI | Application, Infrastructure |

Use cases call the `DbContext` through a small interface in Application, without a generic repository on top of EF Core: EF Core already is a repository and unit of work.

## Alternatives (Các cách khác)

| Option | Cách khác (VI) | Why not |
| --- | --- | --- |
| One project | Một project | Fastest start, but nothing stops endpoint code from reaching into rules, and the rules end up untestable without a database. |
| MediatR + CQRS pipeline | MediatR | Adds indirection (handler lookup) without solving a problem this size has; a plain service call is easier to read and debug. MediatR and AutoMapper also moved to commercial licences in 2025. |
| AutoMapper | AutoMapper | Hides mapping errors until runtime. Hand-written mapping is short here and is where cost fields are deliberately left out (NFR-SEC-05). |
| Generic repository | Repository chung | Duplicates EF Core and blocks its features (`FromSql` for row locks, projections). |

## Consequences (Hệ quả)

- Domain rules are tested by fast unit tests; use cases and SQL by integration tests on real PostgreSQL.
- Infrastructure details (EF Core, Npgsql) never appear in Domain.
