# ShopStock

[![CI](https://github.com/Dinhkhoa127/ShopStock/actions/workflows/ci.yml/badge.svg?branch=develop)](https://github.com/Dinhkhoa127/ShopStock/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Inventory, landed cost and order management for a small shop that sells in store, by chat and on online marketplaces.

Personal learning project. Every shop, product, customer and number in it is fictional.

## Folders

| Folder | Tên (VI) | Contents | Status |
| --- | --- | --- | --- |
| [requirements/](requirements/) | Yêu cầu | BR, FR, US, UC, NFR, traceability matrix | Draft v0.1 |
| [database/](database/) | Cơ sở dữ liệu | ERD, data dictionary, seed data, sample import files | MVP design done |
| [docs/decisions/](docs/decisions/) | Quyết định thiết kế | One short record per architecture decision (ADR) | In progress |
| [docs/workflow.md](docs/workflow.md) | Quy trình Git | Branches, pull requests, commit messages, releases | Done |
| [backend/](backend/) | Backend | ASP.NET Core Web API (N-layer), EF Core migrations, tests | In progress |
| [frontend/web/](frontend/web/) | Web quản trị | React + TypeScript admin web | Not started |
| [frontend/mobile/](frontend/mobile/) | App điện thoại | React Native (Expo) app for barcode scanning | Not started |

## Planned stack

| Layer | Tên (VI) | Choice |
| --- | --- | --- |
| API | API | ASP.NET Core Web API with controllers (.NET 10 LTS) |
| Architecture | Kiến trúc | N-layer: Controller → Service → Repository, Unit of Work, Generic Repository ([ADR-0005](docs/decisions/0005-n-layer-with-repositories.md)) |
| Data access | Truy cập dữ liệu | Entity Framework Core, migrations |
| Database | Cơ sở dữ liệu | PostgreSQL 18, installed locally ([ADR-0006](docs/decisions/0006-local-postgresql-without-docker.md)) |
| Auth | Đăng nhập | ASP.NET Core Identity + JWT access/refresh tokens ([ADR-0007](docs/decisions/0007-sign-in-with-identity-and-jwt.md)) |
| Background jobs | Việc chạy nền | `BackgroundService` + outbox table |
| Web | Web | React, TypeScript, Vite, TanStack Query |
| Mobile | Di động | React Native with Expo (runs on iPhone through Expo Go, no Mac needed) |
| Tests | Kiểm thử | xUnit v3, Moq; integration tests on a real PostgreSQL test database |
| CI | Tích hợp liên tục | GitHub Actions |

## Roadmap

The first release is a **thin but complete slice**: buy goods with their real cost, sell them without overselling, see the profit. It is deployed before anything else is added.

### MVP slice (Phạm vi bản đầu)

| Module | Tên (VI) | Requirements in the MVP |
| --- | --- | --- |
| AUTH | Đăng nhập & người dùng | FR-AUTH-01, FR-AUTH-02, FR-AUTH-03, FR-AUTH-04 |
| PRD | Sản phẩm | FR-PRD-01, FR-PRD-02, FR-PRD-04 |
| WH | Kho & tồn kho | FR-WH-01, FR-WH-02, FR-WH-03 |
| PUR | Nhập hàng & giá vốn | FR-PUR-01, FR-PUR-02, FR-PUR-03, FR-PUR-04, FR-PUR-06 |
| ORD | Đơn bán | FR-ORD-01 to FR-ORD-04, FR-ORD-06 to FR-ORD-09 |
| RPT | Báo cáo | FR-RPT-01, FR-RPT-05 |
| AUD | Nhật ký | FR-AUD-01 |

Later (R2): marketplace import, returns, stock count and adjustments, customers, mobile scanner, then the Should/Could items.

### Milestones (Các mốc)

| # | Milestone | Tên (VI) | Output | Status |
| --- | --- | --- | --- | --- |
| 1 | Requirements | Yêu cầu | `requirements/` | Draft v0.1 |
| M0 | Setup | Dựng khung | N-layer backend solution, local PostgreSQL, first migration, health check, CI | Done |
| M1 | Database design | Thiết kế CSDL | ERD + data dictionary in `database/`, ADRs in `docs/decisions/` | Done |
| M2 | Auth and catalog | Đăng nhập và danh mục | Users, roles, products, warehouses, suppliers; deny-by-default tests | In progress: sign-in, permissions, products, suppliers and warehouses done; user management and audit log next |
| M3 | Purchasing and stock | Nhập hàng và tồn kho | Lots, landed cost (RULE-03), posting, cost layers, movement ledger | — |
| M4 | Sales orders | Đơn bán | Confirm/ship/cancel, FIFO (RULE-04), order profit, concurrency test (NFR-REL-02) | — |
| M5 | Web admin | Web quản trị | Vite + React app, screens for every MVP requirement, web job in CI | — |
| M6 | Reports and deploy | Báo cáo và triển khai | Stock value, sales and profit report, hosted demo, README with screenshots | — |

## License

[MIT](LICENSE)
