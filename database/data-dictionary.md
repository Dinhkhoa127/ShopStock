# Data dictionary – MVP slice (Từ điển dữ liệu)

Every table and column of the MVP, with its type and constraints. The diagrams are in [erd.md](erd.md). The real schema is created by EF Core migrations in `backend/` (NFR-DATA-03). This file is the design they follow, and it changes together with them.

## 1. General rules (Quy tắc chung)

| Topic | Chủ đề (VI) | Rule |
| --- | --- | --- |
| Names | Tên | `snake_case`, tables in plural (`sales_orders`). Code and database in English (D-07). |
| Keys | Khóa | `bigint generated always as identity`. Documents also get a readable number from a PostgreSQL sequence (`PL-000001`, `SO-000001`). |
| Money | Tiền | `numeric(18,0)` for document amounts in whole VND; `numeric(19,4)` for unit costs and cost values. Never `real`/`double` (NFR-DATA-02). |
| Quantities | Số lượng | `integer`. Quantities on lines are > 0 (RULE-14). |
| Time | Thời gian | `timestamptz`, stored in UTC (NFR-DATA-01). Dates without time (invoice date) use `date`. |
| Statuses and types | Trạng thái, loại | `text` with a `CHECK (... IN (...))`. Easier to read and to extend in a migration than PostgreSQL enum types. |
| Optimistic concurrency | Chống ghi đè | Editable documents use PostgreSQL's system column `xmin` as a concurrency token: two people saving the same draft → the second gets HTTP 409. |
| Deleting | Xóa | Foreign keys are `ON DELETE RESTRICT`, except document lines (`CASCADE` from their document, and only drafts can be deleted). Products, warehouses, suppliers and users are deactivated, never deleted (FR-PRD-04). |
| Append-only tables | Bảng chỉ thêm | `stock_movements`, `cost_layer_consumptions`, `audit_entries`: the code has no update or delete path (NFR-REL-04). |

The type names `vnd` and `cost4` in the tables below mean `numeric(18,0)` and `numeric(19,4)`. `text(n)` means text of at most n characters; EF Core creates it as `character varying(n)`.

## 2. Users and access (Người dùng và đăng nhập)

### `users` (Người dùng)

Built on ASP.NET Core Identity (`IdentityUser<long>`), renamed to `snake_case`. Identity also creates `user_claims`, `user_logins` and `user_tokens`. They are unused for now and kept because Identity expects them.

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK, identity | |
| `email` | Email | text(254) | no | | Sign-in name |
| `normalized_email` | Email chuẩn hóa | text(254) | no | UK | Upper-case email; makes the email unique ignoring case |
| `user_name`, `normalized_user_name` | Tên đăng nhập | text(254) | no | UK on normalized | Identity requires it; set equal to the email |
| `password_hash` | Mật khẩu đã băm | text | no | | Identity's PBKDF2 hasher (NFR-SEC-01) |
| `security_stamp` | Dấu bảo mật | text | no | | Set by Identity and changed with the password. The API does not check it: refresh tokens are revoked in `refresh_tokens`, and access tokens expire within 15 minutes (ADR-0007) |
| `lockout_end`, `access_failed_count`, `lockout_enabled` | Khóa tạm | | | | Used by FR-AUTH-05 (R2) |
| `full_name` | Họ tên | text(100) | no | | |
| `role` | Vai trò | text | no | `owner`, `warehouse`, `sales` | Exactly one role per user (FR-AUTH-03) |
| `is_active` | Đang hoạt động | boolean | no | default `true` | Deactivated users cannot sign in |
| `must_change_password` | Phải đổi mật khẩu | boolean | no | default `true` | Set when the Owner creates the user |
| `created_at` | Ngày tạo | timestamptz | no | | |

Identity's other columns (`phone_number`, `two_factor_enabled`, …) exist but are not used.

### `refresh_tokens` (Token làm mới)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `user_id` | Người dùng | bigint | no | FK `users` | |
| `token_hash` | Token đã băm | text(64) | no | UK | SHA-256 of the token. The token itself is never stored (NFR-SEC-02) |
| `family_id` | Nhóm token | uuid | no | | All tokens that came from one sign-in. Reusing an already rotated token revokes the whole family |
| `client` | Thiết bị | text | no | `web`, `mobile` | |
| `created_at` | Ngày tạo | timestamptz | no | | |
| `expires_at` | Hết hạn | timestamptz | no | | 7 days after creation |
| `revoked_at` | Ngày thu hồi | timestamptz | yes | | |
| `revoked_reason` | Lý do thu hồi | text | yes | `rotated`, `signed_out`, `reuse_detected`, `user_deactivated`, `password_changed` | |
| `replaced_by_id` | Token thay thế | bigint | yes | FK `refresh_tokens` | The token issued when this one was rotated |

Indexes: `(user_id) WHERE revoked_at IS NULL`, to revoke every active token of a user quickly; `(family_id)`, to revoke one session.

### `audit_entries` (Nhật ký thao tác)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `occurred_at` | Thời điểm | timestamptz | no | | |
| `user_id` | Người làm | bigint | yes | FK `users` | Null only for the background worker (R2) |
| `action` | Thao tác | text(100) | no | | E.g. `purchase_lot.posted`, `sales_order.confirmed` |
| `entity_type` | Loại đối tượng | text(50) | no | | E.g. `purchase_lot` |
| `entity_id` | Mã đối tượng | bigint | no | | |
| `summary` | Tóm tắt thay đổi | jsonb | yes | | Changed fields before → after. Never passwords or tokens (NFR-SEC-12) |
| `request_id` | Mã request | text(64) | yes | | Same ID as in the logs and in error responses (NFR-MNT-05) |

Indexes: `(entity_type, entity_id)`, `(occurred_at DESC)`, `(user_id, occurred_at DESC)`.

## 3. Catalog (Danh mục)

### `products` (Sản phẩm)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `sku` | Mã hàng | text(50) | no | UK | Stored trimmed and upper-case |
| `name` | Tên | text(200) | no | | |
| `barcode` | Mã vạch | text(50) | yes | UK where not null | EAN-13, Code 128 or QR content |
| `unit` | Đơn vị tính | text(20) | no | default `'cái'` | |
| `selling_price` | Giá bán | vnd | yes | ≥ 0 | Default unit price for new order lines. Null until the Owner sets it |
| `weight_grams` | Khối lượng (g) | integer | yes | ≥ 0 | |
| `low_stock_threshold` | Ngưỡng sắp hết | integer | no | ≥ 0, default 0 | |
| `status` | Trạng thái | text | no | `active`, `inactive` | Inactive: cannot be added to new orders or lots |
| `created_at`, `updated_at` | Ngày tạo, sửa | timestamptz | no | | |

Indexes: one trigram GIN index (`pg_trgm`) on `name`, `sku` and `barcode` for "part of the name, SKU or barcode" search (FR-PRD-02); the unique index on `barcode` serves the scan lookup (NFR-PERF-03). All three columns have to be in the search index: with `name OR sku OR barcode` and no index on `barcode`, PostgreSQL reads the whole table. Measured on 100,000 rows: 172 ms without, 2 ms with the three-column index.

### `warehouses` (Kho)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `code` | Mã kho | text(20) | no | UK | Stored trimmed and upper-case |
| `name` | Tên kho | text(100) | no | | |
| `type` | Loại kho | text | no | `sellable`, `return_hold`, `damaged` | Only `sellable` stock is ever available (RULE-02). Fixed once the warehouse exists |
| `is_active` | Đang dùng | boolean | no | default `true` | |
| `created_at` | Ngày tạo | timestamptz | no | | |

Seed: `MAIN` (sellable), `RETURNS` (return_hold), `DAMAGED` (damaged), as required by US-04.

### `suppliers` (Nhà cung cấp)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `name` | Tên | text(200) | no | | |
| `contact_name` | Người liên hệ | text(100) | yes | | |
| `phone` | Điện thoại | text(20) | yes | | |
| `email` | Email | text(254) | yes | | |
| `note` | Ghi chú | text(1000) | yes | | |
| `is_active` | Đang giao dịch | boolean | no | default `true` | |
| `created_at`, `updated_at` | Ngày tạo, sửa | timestamptz | no | | |

## 4. Stock (Tồn kho)

### `stock_levels` (Tồn theo kho)

One row per product and warehouse, created the first time stock moves there. This is the row that gets locked when an order is confirmed ([ADR-0001](../docs/decisions/0001-stock-concurrency.md)).

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `product_id` | Sản phẩm | bigint | no | PK, FK `products` | |
| `warehouse_id` | Kho | bigint | no | PK, FK `warehouses` | |
| `on_hand` | Tồn thực tế | integer | no | ≥ 0, default 0 | |
| `reserved` | Đang giữ | integer | no | ≥ 0, ≤ `on_hand`, default 0 | |
| `available` | Có thể bán | integer | no | generated: `on_hand - reserved` | Never negative because of the check above (RULE-01) |
| `updated_at` | Ngày cập nhật | timestamptz | no | | |

`CHECK (reserved <= on_hand)` is the last line of defence against overselling: even a bug in the code cannot save a negative available quantity.

### `cost_layers` (Lớp giá vốn)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `product_id` | Sản phẩm | bigint | no | FK `products` | |
| `warehouse_id` | Kho | bigint | no | FK `warehouses` | |
| `received_at` | Thời điểm nhập | timestamptz | no | | Posting time; FIFO takes the smallest first, then the smallest `id` (RULE-04) |
| `unit_cost` | Giá vốn đơn vị | cost4 | no | ≥ 0 | Unit landed cost of the line |
| `original_quantity` | Số lượng ban đầu | integer | no | > 0 | |
| `remaining_quantity` | Số lượng còn lại | integer | no | 0 … `original_quantity` | |
| `remaining_value` | Giá trị còn lại | cost4 | no | ≥ 0 | Starts at line amount + allocated cost (exact). See [ADR-0002](../docs/decisions/0002-fifo-cost-layers.md) |
| `purchase_lot_line_id` | Dòng lô nhập | bigint | yes | FK `purchase_lot_lines`, UK | Source. R2 adds `return_line_id` and `stock_adjustment_id`; a check keeps exactly one source set |
| `created_at` | Ngày tạo | timestamptz | no | | |

Index: `(product_id, warehouse_id, received_at, id) WHERE remaining_quantity > 0`. It is a partial index, so FIFO only reads layers that still have stock.

### `stock_movements` (Sổ biến động tồn)

One row per product and warehouse for each stock change, written in the same transaction (RULE-12).

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `occurred_at` | Thời điểm | timestamptz | no | | |
| `product_id` | Sản phẩm | bigint | no | FK `products` | |
| `warehouse_id` | Kho | bigint | no | FK `warehouses` | |
| `on_hand_change` | Thay đổi tồn thực tế | integer | no | | + in, − out |
| `reserved_change` | Thay đổi đang giữ | integer | no | | |
| `value_change` | Thay đổi giá trị | cost4 | no | | + layers created, − layers consumed. Owner only (NFR-SEC-05) |
| `reason` | Lý do | text | no | `lot_posted`, `order_confirmed`, `order_shipped`, `order_cancelled` | R2 adds return and adjustment reasons |
| `purchase_lot_id` | Lô nhập nguồn | bigint | yes | FK `purchase_lots` | |
| `sales_order_id` | Đơn bán nguồn | bigint | yes | FK `sales_orders` | |
| `user_id` | Người làm | bigint | yes | FK `users` | |

Checks: `num_nonnulls(purchase_lot_id, sales_order_id) = 1` (exactly one source document); at least one of the three changes is not 0.
Indexes: `(product_id, warehouse_id, occurred_at DESC, id DESC)` for the history screen; `(purchase_lot_id)`, `(sales_order_id)`.

What each event writes:

| Event | Sự kiện (VI) | `on_hand_change` | `reserved_change` | `value_change` |
| --- | --- | --- | --- | --- |
| Lot posted | Ghi sổ lô | + qty | 0 | + line amount + allocated cost |
| Order confirmed | Xác nhận đơn | 0 | + qty | 0 |
| Order shipped | Xuất kho | − qty | − qty | − COGS of the line |
| Confirmed order cancelled | Hủy đơn đã xác nhận | 0 | − qty | 0 |

## 5. Purchasing (Nhập hàng)

### `purchase_lots` (Lô nhập)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `number` | Số lô | text(20) | no | UK | `PL-` + 6 digits from `purchase_lot_number_seq` |
| `supplier_id` | Nhà cung cấp | bigint | no | FK `suppliers` | |
| `warehouse_id` | Kho nhận | bigint | no | FK `warehouses` | Must be `sellable` (checked in code) |
| `invoice_number` | Số hóa đơn | text(50) | no | | |
| `invoice_date` | Ngày hóa đơn | date | no | | |
| `allocation_method` | Cách phân bổ | text | no | `by_value`, `by_quantity`; default `by_value` | RULE-03 |
| `status` | Trạng thái | text | no | `draft`, `posted`, `cancelled` | |
| `goods_amount` | Tiền hàng | vnd | no | ≥ 0 | Σ line amounts, recalculated on every change |
| `extra_cost_amount` | Tổng chi phí phụ | vnd | no | ≥ 0 | Σ extra costs |
| `note` | Ghi chú | text(1000) | yes | | |
| `created_at`, `created_by` | Ngày tạo, người tạo | timestamptz, bigint | no | FK `users` | |
| `updated_at` | Ngày sửa | timestamptz | no | | |
| `posted_at`, `posted_by` | Ngày ghi sổ, người ghi sổ | timestamptz, bigint | yes | FK `users` | Set together, only when posted |
| `cancelled_at` | Ngày hủy | timestamptz | yes | | |

Checks: `posted_at IS NOT NULL` exactly when `status = 'posted'`.
Unique: `(supplier_id, invoice_number) WHERE status <> 'cancelled'`, so the same supplier invoice cannot be entered twice.

### `purchase_lot_lines` (Dòng lô nhập)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `purchase_lot_id` | Lô nhập | bigint | no | FK `purchase_lots` cascade | |
| `line_no` | Số dòng | integer | no | > 0 | Display order |
| `product_id` | Sản phẩm | bigint | no | FK `products` | |
| `quantity` | Số lượng | integer | no | > 0 | |
| `unit_price` | Đơn giá mua | vnd | yes | ≥ 0 | Null until the Owner enters it; posting needs it. Owner only (NFR-SEC-05) |
| `line_amount` | Thành tiền | vnd | yes | generated: `quantity * unit_price` | Null while there is no price. Owner only |
| `allocated_cost` | Chi phí phụ phân bổ | vnd | no | ≥ 0, default 0 | RULE-03, recalculated on every change |
| `unit_landed_cost` | Giá vốn đơn vị | cost4 | yes | ≥ 0 | `(line_amount + allocated_cost) / quantity`, 4 decimals. Null while there is no price. Owner only |

Unique: `(purchase_lot_id, line_no)` and `(purchase_lot_id, product_id)`. A product appears once per lot, which keeps the receiving check (FR-PUR-05) unambiguous.

### `purchase_lot_costs` (Chi phí phụ của lô)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `purchase_lot_id` | Lô nhập | bigint | no | FK `purchase_lots` cascade | |
| `type` | Loại chi phí | text | no | `shipping`, `import_tax`, `customs_fee`, `other` | |
| `amount` | Số tiền | vnd | no | > 0 | |
| `note` | Ghi chú | text(500) | yes | | |

## 6. Sales (Bán hàng)

### `sales_orders` (Đơn bán)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `number` | Số đơn | text(20) | no | UK | `SO-` + 6 digits from `sales_order_number_seq` |
| `channel` | Kênh bán | text | no | `manual`, `marketplace_a`, `marketplace_b` | |
| `external_order_id` | Mã đơn trên sàn | text(50) | yes | UK with `channel` where not null | Import key (RULE-09) |
| `warehouse_id` | Kho xuất | bigint | no | FK `warehouses` | Must be `sellable` (RULE-02) |
| `status` | Trạng thái | text | no | `draft`, `confirmed`, `shipped`, `completed`, `cancelled` | Moves only as in FR §14.1 (RULE-07) |
| `goods_amount` | Tiền hàng | vnd | no | ≥ 0 | Σ quantity × unit price |
| `order_discount` | Giảm giá đơn | vnd | no | ≥ 0, default 0 | |
| `discount_amount` | Tổng giảm giá | vnd | no | ≥ 0, ≤ `goods_amount` | Σ line discounts + order discount |
| `shipping_fee` | Phí ship thu khách | vnd | no | ≥ 0, default 0 | Pass-through, not in profit (D-06) |
| `total_amount` | Tổng thanh toán | vnd | no | | `goods_amount - discount_amount + shipping_fee` |
| `cogs_amount` | Giá vốn hàng bán | cost4 | yes | | Σ line COGS, set when shipped. Owner only |
| `note` | Ghi chú | text(1000) | yes | | |
| `cancel_reason` | Lý do hủy | text(500) | yes | required when cancelled | |
| `created_at`, `created_by` | Ngày tạo, người tạo | timestamptz, bigint | no | FK `users` | |
| `updated_at` | Ngày sửa | timestamptz | no | | |
| `confirmed_at`, `confirmed_by` | Xác nhận lúc, bởi | timestamptz, bigint | yes | | |
| `shipped_at`, `shipped_by` | Xuất kho lúc, bởi | timestamptz, bigint | yes | | Reports use this date (UC-09) |
| `completed_at` | Hoàn tất lúc | timestamptz | yes | | |
| `cancelled_at`, `cancelled_by` | Hủy lúc, bởi | timestamptz, bigint | yes | | |

Indexes: `(status, created_at DESC)` for the order list; `(shipped_at)` for reports.
Not stored: profit and margin. They are calculated when read (RULE-15), so they can never disagree with their inputs. R2 adds `customer_id`, marketplace fees and refunds.

### `sales_order_lines` (Dòng đơn bán)

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `sales_order_id` | Đơn bán | bigint | no | FK `sales_orders` cascade | |
| `line_no` | Số dòng | integer | no | > 0 | |
| `product_id` | Sản phẩm | bigint | no | FK `products` | |
| `quantity` | Số lượng | integer | no | > 0 | |
| `unit_price` | Đơn giá bán | vnd | no | ≥ 0 | Defaults from `products.selling_price` |
| `discount_amount` | Giảm giá dòng | vnd | no | ≥ 0, ≤ quantity × unit price | |
| `cogs_amount` | Giá vốn dòng | cost4 | yes | | Set when shipped (RULE-04). Owner only |

Unique: `(sales_order_id, line_no)` and `(sales_order_id, product_id)`. Adding a product that is already on the order increases its quantity.

### `cost_layer_consumptions` (Phần lớp giá vốn đã xuất)

One row per cost layer used by an order line at shipping.

| Column | Tên (VI) | Type | Null | Constraint / default | Description |
| --- | --- | --- | --- | --- | --- |
| `id` | Mã | bigint | no | PK | |
| `sales_order_line_id` | Dòng đơn bán | bigint | no | FK `sales_order_lines` | |
| `cost_layer_id` | Lớp giá vốn | bigint | no | FK `cost_layers` | |
| `quantity` | Số lượng lấy | integer | no | > 0 | |
| `unit_cost` | Giá vốn đơn vị | cost4 | no | | Copied from the layer |
| `value` | Giá trị | cost4 | no | ≥ 0 | See [ADR-0002](../docs/decisions/0002-fifo-cost-layers.md) for rounding |
| `created_at` | Ngày tạo | timestamptz | no | | |

Indexes: `(sales_order_line_id)`, `(cost_layer_id)`. Late costs (FR-PUR-08) and returns (RULE-10) use this table to find which sold units came from which layer.

## 7. Reconciliation checks (Kiểm tra khớp số)

These must always hold. A test checks them (NFR-REL-05).

| Check | Kiểm tra (VI) |
| --- | --- |
| `stock_levels.on_hand` = Σ `stock_movements.on_hand_change` per product and warehouse | Tồn thực tế khớp sổ |
| `stock_levels.reserved` = Σ `stock_movements.reserved_change` | Đang giữ khớp sổ |
| Σ `cost_layers.remaining_quantity` = `on_hand` for sellable warehouses | Lớp giá vốn khớp tồn |
| Σ `cost_layers.remaining_value` = Σ `stock_movements.value_change` | Giá trị tồn khớp sổ |
| `sales_order_lines.cogs_amount` = Σ `cost_layer_consumptions.value` of that line | Giá vốn dòng khớp phần đã xuất |
| Σ `purchase_lot_lines.allocated_cost` = `purchase_lots.extra_cost_amount` | Phân bổ đủ chi phí phụ (RULE-03) |
