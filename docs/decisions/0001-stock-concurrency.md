# ADR-0001 Lock stock rows on confirm, plus a database check (Khóa dòng tồn khi xác nhận đơn)

Status: Accepted, 14/12/2026

## Problem (Vấn đề)

Two sales staff confirm orders for the last unit at the same moment. Both read "available = 1", both reserve, and the shop has sold a unit it does not have (BR-04, NFR-REL-02). Confirming must also be all-or-nothing and, when it fails, list **every** short line with its available quantity (RULE-05).

## Decision (Quyết định)

Confirm, ship and cancel run in one database transaction that:

1. Locks the order row (`SELECT … FOR UPDATE`) and checks its status, so a double click or a second tab sees the new status and does nothing (NFR-REL-03).
2. Locks the `stock_levels` rows of every product on the order with `SELECT … FOR UPDATE`, **always in `product_id` order**, so two orders that share products cannot deadlock.
3. Reads `available` for every line, collects every short line, and if any is short rolls back and returns them all.
4. Otherwise updates the rows, writes the movements and the audit entry, then commits.

The table also has `CHECK (reserved <= on_hand)`. If a bug ever skipped step 2, the database would refuse the write instead of storing overselling.

## Alternatives (Các cách khác)

| Option | Cách khác (VI) | Why not |
| --- | --- | --- |
| Optimistic concurrency (version column, retry on conflict) | Khóa lạc quan | Under a sale rush the same hot rows conflict again and again; retries make the result depend on timing. Fine for editing drafts, so drafts use it (`xmin`). |
| One conditional `UPDATE … WHERE on_hand - reserved >= @qty` per line | Một câu UPDATE có điều kiện | No explicit lock needed, but it stops at the first short line, while RULE-05 must report all of them. |
| `SERIALIZABLE` isolation | Mức cô lập SERIALIZABLE | Correct, but failures surface as serialization errors that must be retried, and are harder to explain to the user. |
| Lock in the application (C# `lock`, Redis) | Khóa ở tầng ứng dụng | Breaks with more than one API instance, or adds a new service to run. The database already has row locks. |

## Consequences (Hệ quả)

- Proven by an integration test against a real PostgreSQL database (ADR-0006): 20 parallel confirms for 10 available units → exactly 10 reserved.
- In code, the lock query lives in the stock repository and the whole operation runs inside `IUnitOfWork.ExecuteInTransactionAsync` (ADR-0005).
- Orders for the same products wait for each other for a few milliseconds. With 1–10 staff (A-01) this is invisible.
- The lock is taken through a raw SQL query (`FromSql`), because EF Core has no `FOR UPDATE` in LINQ.
