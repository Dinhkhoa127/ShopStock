# Database (Cơ sở dữ liệu)

Status: **MVP design done** (14/12/2026). Seed data and sample files come later.

| Item | Tên (VI) | File |
| --- | --- | --- |
| Entity–relationship diagram | Sơ đồ thực thể – quan hệ (ERD) | [erd.md](erd.md) (Mermaid) |
| Data dictionary | Từ điển dữ liệu | [data-dictionary.md](data-dictionary.md): every table, column, type, constraint |
| Seed data | Dữ liệu mẫu | `seed/`: fictional products, lots, orders (NFR-DATA-05) |
| Sample import files | File mẫu để nhập | `samples/`: product CSV and marketplace order CSV format (D-02) |

Schema changes are made as **EF Core migrations inside `backend/`** (NFR-DATA-03), not as hand-written SQL here. This folder holds the design and the data, not the migrations.
