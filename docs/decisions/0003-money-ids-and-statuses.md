# ADR-0003 Money as numeric, bigint keys, statuses as checked text (Kiểu tiền, khóa, trạng thái)

Status: Accepted, 14/12/2026

## Decisions (Quyết định)

| Topic | Chủ đề (VI) | Choice | Why | Rejected |
| --- | --- | --- | --- | --- |
| Money | Tiền | `numeric(18,0)` for amounts, `numeric(19,4)` for unit costs; `decimal` in C# | Exact decimal maths. 0.1 + 0.2 is exactly 0.3. | `double`: binary fractions cause rounding errors. `bigint` of VND: fine for amounts but cannot hold 4-decimal unit costs. |
| Primary keys | Khóa chính | `bigint` identity | Small, ordered (good for indexes), easy to read in logs and URLs. One database, so no need for globally unique IDs. | `uuid`: larger and random order. Would be the choice if IDs were created offline on phones. |
| Document numbers | Số chứng từ | `PL-000001`, `SO-000001` from PostgreSQL sequences | Sequences are safe under concurrency without locking. Gaps after a rollback are acceptable for internal documents. | `MAX(number) + 1`: two requests get the same number. |
| Statuses and types | Trạng thái, loại | `text` + `CHECK (… IN (…))`, C# enum stored as string | Readable in SQL, easy to add a value in a migration. | PostgreSQL `enum` types: adding or removing values needs special migrations. Integers: unreadable in the database. |
| Times | Thời gian | `timestamptz` in UTC; shown as Asia/Ho_Chi_Minh | No confusion when the server runs in another time zone. | `timestamp` without zone. |
