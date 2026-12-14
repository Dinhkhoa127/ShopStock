# ADR-0002 FIFO through cost layers that track their remaining value (FIFO bằng lớp giá vốn)

Status: Accepted, 14/12/2026

## Problem (Vấn đề)

Cost of goods sold must follow FIFO (RULE-04), and stock value must equal the remaining cost exactly (BR-02). Unit landed cost has 4 decimals, so `quantity × unit cost` does not always give back the amount that was paid. Example: 3 units for 100,000 → unit cost 33,333.3333. Three units at that cost = 99,999.9999, so 0.0001 VND would disappear.

## Decision (Quyết định)

- Posting a lot line creates a **cost layer** with `original_quantity`, `remaining_quantity`, `unit_cost` and `remaining_value`. `remaining_value` starts at the exact amount paid: line amount + allocated extra cost.
- Shipping takes layers of that product and warehouse ordered by `received_at`, then `id`, and locks them (`FOR UPDATE`). From each layer it takes `min(needed, remaining_quantity)`:
  - if it takes **all** remaining units, the value taken is `remaining_value`;
  - otherwise the value taken is `round(units × unit_cost, 4)`.
- Each piece taken is one `cost_layer_consumptions` row. The line's COGS is the sum of its pieces.

The "last units take what is left" step means a layer ends at exactly 0 value when it ends at 0 units. Stock value and total COGS always add up to what was paid.

## Alternatives (Các cách khác)

| Option | Cách khác (VI) | Why not |
| --- | --- | --- |
| Weighted average cost | Giá vốn bình quân gia quyền | Simpler, but the requirement is FIFO; and the owner cannot see which lot a sale came from. |
| Compute FIFO on the fly from the movement history | Tính FIFO lại từ lịch sử mỗi lần | Slow, and the result of an old sale could change if history is corrected. Storing the consumption freezes it (RULE-13). |
| Store only `remaining_quantity`, value = quantity × unit cost | Chỉ lưu số lượng còn | Loses fractions of a VND each time; stock value would drift from the ledger. |

## Consequences (Hệ quả)

- Reconciliation checks in the data dictionary (§7) hold exactly, not "within rounding".
- Returns (RULE-10) and late costs (FR-PUR-08) in R2 can find which layer each sold unit came from.
- If layers do not cover the quantity to ship, that is a data error: the transaction rolls back (UC-04 5c).
