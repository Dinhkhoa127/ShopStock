# Changelog

All notable changes to ShopStock. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and versions follow [Semantic Versioning](https://semver.org/). The release process is in [docs/workflow.md](docs/workflow.md).

## [Unreleased]

### Added

- Sign-in, session refresh and sign-out with a 15-minute JWT access token and a one-time refresh token (FR-AUTH-01, FR-AUTH-02). The web gets the refresh token as an httpOnly cookie, mobile in the response body.
- Reusing an old refresh token ends the whole session.
- A temporary password must be replaced at the first sign-in (part of FR-AUTH-03).
- Every endpoint needs sign-in unless it is explicitly open (NFR-SEC-03), and business endpoints check a permission from the matrix (FR-AUTH-04).
- The first Owner account is created from the configuration when the database has no users.
- ADR-0007 on sign-in and tokens.
- Products API: search by part of the name, SKU or barcode, filter by status, get, create, edit (FR-PRD-01, FR-PRD-02). A product is set inactive instead of deleted (FR-PRD-04).
- Selling prices have their own endpoint, for the Owner only. A new product has no price until the Owner sets it.
- Suppliers API: search, get, create, edit (FR-PUR-01). Warehouse staff can view suppliers; only the Owner edits them.
- Warehouses can be edited and switched off. The last active warehouse of a type must stay (FR-WH-01).

### Changed

- The warehouses API now needs sign-in. Only the Owner can create a warehouse.
- Requirements: Warehouse can create draft purchase lots with quantities. Purchase prices, extra costs and posting stay with the Owner (FR-PUR-02, FR-PUR-06, UC-02).

### Security

- `Microsoft.Bcl.Cryptography` pinned to 10.0.16, because of CVE-2026-128145 in the version that came in through another package.

## [0.1.0] - 2026-12-14

Milestones M0 (setup) and M1 (database design), and the first table of M2.

### Added

- Requirements v0.1: 10 business requirements, 63 functional requirements, 16 business rules, 31 user stories, 11 use cases, non-functional requirements, generated traceability matrix.
- MVP database design: ERD and data dictionary for 15 tables.
- Architecture decision records ADR-0001 to ADR-0006.
- Backend on .NET 10 LTS, N-layer: API → Services → Repositories with Unit of Work and Generic Repository.
- PostgreSQL schema through EF Core migrations; seed data for the three default warehouses (US-04).
- Warehouses API: list (paged), get by ID, create (FR-WH-01).
- Landed cost allocation rule (RULE-03) with unit tests.
- `/health` endpoint reporting API and database status (NFR-MNT-06).
- Error responses as RFC 9457 problem details with a stable `code` (NFR-USE-04).
- CI on GitHub Actions: build, unit and integration tests on PostgreSQL 18, secret scan.
- Git workflow, pull request and issue templates, Dependabot, MIT licence.

[Unreleased]: https://github.com/Dinhkhoa127/ShopStock/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/Dinhkhoa127/ShopStock/releases/tag/v0.1.0
