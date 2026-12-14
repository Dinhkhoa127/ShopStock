# ADR-0006 Local PostgreSQL instead of Docker (Dùng PostgreSQL cài trên máy thay cho Docker)

Status: Accepted, 14/12/2026

## Problem (Vấn đề)

Docker Desktop makes the development laptop stutter. The plan was to run PostgreSQL in Docker Compose and the integration tests with Testcontainers, which both need Docker running.

## Decision (Quyết định)

- Development uses the **PostgreSQL 18 installed on Windows**, the same major version as everywhere else.
- One login, `shopstock`, with the right to create databases. It owns two databases:

| Database | CSDL (VI) | Used by | Life |
| --- | --- | --- | --- |
| `shopstock` | CSDL phát triển | The API when run locally | Kept; migrations and seed data applied at start-up |
| `shopstock_test` | CSDL kiểm thử | Integration tests | Dropped and rebuilt from the migrations at the start of every test run |

- The test fixture refuses any database whose name does not end in `_test`, so a wrong connection string can never wipe real data.
- Connection strings live in user-secrets on the laptop. In CI, GitHub Actions starts PostgreSQL 18 as a service container (Docker then runs on GitHub's machine, not the laptop) and passes the connection string as an environment variable.

## Alternatives (Các cách khác)

| Option | Cách khác (VI) | Why not |
| --- | --- | --- |
| Keep Docker and Testcontainers | Giữ Docker | Each test run gets a fresh container, but the laptop becomes hard to use. |
| EF Core InMemory or SQLite in tests | CSDL giả khi test | Fast, but neither supports `SELECT … FOR UPDATE` or behaves like PostgreSQL's constraints. They would hide exactly the bugs ADR-0001 is about. |
| Run tests against the development database | Test trên CSDL phát triển | Tests would delete or pollute data you are working with. |

## Consequences (Hệ quả)

- Every developer needs PostgreSQL installed locally (README, "Run locally").
- All tests in one run share one database, so tests must not depend on exact row counts and must use unique codes for what they create.
- Tests still run against real PostgreSQL, so row locks, check constraints and unique indexes are tested for real.
