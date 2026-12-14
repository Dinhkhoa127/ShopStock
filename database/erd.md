# ERD – MVP slice (Sơ đồ thực thể – quan hệ)

The tables the MVP needs, split into three diagrams so each one stays readable. Column types and every constraint are in [data-dictionary.md](data-dictionary.md). Tables planned for R2 are listed at the end, so the MVP design already leaves room for them.

Conventions used in the diagrams:

| Mark | Ý nghĩa (VI) | Meaning |
| --- | --- | --- |
| `PK` | Khóa chính | Primary key |
| `FK` | Khóa ngoại | Foreign key |
| `UK` | Duy nhất | Unique |
| `vnd` | Tiền VND | `numeric(18,0)`: whole VND (RULE-14) |
| `cost4` | Giá vốn 4 số lẻ | `numeric(19,4)`: unit cost or cost value (RULE-14) |

## 1. Catalog, purchasing and stock (Danh mục, nhập hàng, tồn kho)

How a purchase lot becomes stock: posting a lot creates one cost layer per line, adds to `stock_levels` and writes one movement per line.

```mermaid
erDiagram
    suppliers ||--o{ purchase_lots : supplies
    warehouses ||--o{ purchase_lots : "receives into"
    purchase_lots ||--|{ purchase_lot_lines : contains
    purchase_lots ||--o{ purchase_lot_costs : "extra costs"
    products ||--o{ purchase_lot_lines : ""
    purchase_lot_lines ||--o| cost_layers : "creates on posting"
    products ||--o{ cost_layers : ""
    warehouses ||--o{ cost_layers : ""
    products ||--o{ stock_levels : ""
    warehouses ||--o{ stock_levels : ""

    products {
        bigint id PK
        text sku UK
        text name
        text barcode UK "nullable"
        text unit
        vnd selling_price
        int low_stock_threshold
        text status "active | inactive"
    }
    warehouses {
        bigint id PK
        text code UK
        text name
        text type "sellable | return_hold | damaged"
    }
    suppliers {
        bigint id PK
        text name
        text phone
        text email
    }
    purchase_lots {
        bigint id PK
        text number UK "PL-000001"
        bigint supplier_id FK
        bigint warehouse_id FK
        text invoice_number
        date invoice_date
        text allocation_method "by_value | by_quantity"
        text status "draft | posted | cancelled"
        vnd goods_amount
        vnd extra_cost_amount
        timestamptz posted_at
    }
    purchase_lot_lines {
        bigint id PK
        bigint purchase_lot_id FK
        bigint product_id FK
        int quantity
        vnd unit_price
        vnd line_amount "generated"
        vnd allocated_cost
        cost4 unit_landed_cost
    }
    purchase_lot_costs {
        bigint id PK
        bigint purchase_lot_id FK
        text type "shipping | import_tax | customs_fee | other"
        vnd amount
    }
    cost_layers {
        bigint id PK
        bigint product_id FK
        bigint warehouse_id FK
        bigint purchase_lot_line_id FK "UK"
        timestamptz received_at "FIFO order"
        cost4 unit_cost
        int original_quantity
        int remaining_quantity
        cost4 remaining_value
    }
    stock_levels {
        bigint product_id PK, FK
        bigint warehouse_id PK, FK
        int on_hand
        int reserved
        int available "generated: on_hand - reserved"
    }
```

## 2. Sales orders and FIFO (Đơn bán và FIFO)

How shipping records cost: each order line consumes cost layers oldest first. Each piece taken is one `cost_layer_consumptions` row, so the COGS of every line can be explained layer by layer.

```mermaid
erDiagram
    warehouses ||--o{ sales_orders : "ships from"
    sales_orders ||--|{ sales_order_lines : contains
    products ||--o{ sales_order_lines : ""
    sales_order_lines ||--o{ cost_layer_consumptions : "COGS taken from"
    cost_layers ||--o{ cost_layer_consumptions : "consumed by"

    sales_orders {
        bigint id PK
        text number UK "SO-000001"
        text channel "manual | marketplace_a | marketplace_b"
        text external_order_id "UK with channel"
        bigint warehouse_id FK
        text status "draft | confirmed | shipped | completed | cancelled"
        vnd goods_amount
        vnd discount_amount
        vnd shipping_fee
        vnd total_amount
        cost4 cogs_amount "set when shipped"
    }
    sales_order_lines {
        bigint id PK
        bigint sales_order_id FK
        bigint product_id FK
        int quantity
        vnd unit_price
        vnd discount_amount
        cost4 cogs_amount "set when shipped"
    }
    cost_layer_consumptions {
        bigint id PK
        bigint sales_order_line_id FK
        bigint cost_layer_id FK
        int quantity
        cost4 unit_cost
        cost4 value
    }
    cost_layers {
        bigint id PK
        int remaining_quantity
        cost4 remaining_value
    }
```

## 3. Ledger, users and audit (Sổ kho, người dùng, nhật ký)

Every stock change writes one `stock_movements` row that points to the document that caused it. Every write action writes one `audit_entries` row.

```mermaid
erDiagram
    products ||--o{ stock_movements : ""
    warehouses ||--o{ stock_movements : ""
    purchase_lots ||--o{ stock_movements : "source"
    sales_orders ||--o{ stock_movements : "source"
    users ||--o{ stock_movements : "done by"
    users ||--o{ refresh_tokens : "signed in with"
    users ||--o{ audit_entries : "done by"

    stock_movements {
        bigint id PK
        timestamptz occurred_at
        bigint product_id FK
        bigint warehouse_id FK
        int on_hand_change
        int reserved_change
        cost4 value_change
        text reason
        bigint purchase_lot_id FK "one source only"
        bigint sales_order_id FK "one source only"
        bigint user_id FK
    }
    users {
        bigint id PK
        text email UK
        text full_name
        text role "owner | warehouse | sales"
        bool is_active
        bool must_change_password
    }
    refresh_tokens {
        bigint id PK
        bigint user_id FK
        text token_hash UK
        uuid family_id
        timestamptz expires_at
        timestamptz revoked_at
    }
    audit_entries {
        bigint id PK
        timestamptz occurred_at
        bigint user_id FK
        text action
        text entity_type
        bigint entity_id
        jsonb summary
        text request_id
    }
```

## 4. Planned for R2 (Bảng dự kiến cho R2)

These tables are not created in the MVP. Each one only adds columns or rows next to the MVP tables, so no MVP table has to be redesigned.

| Table | Tên (VI) | For | Links to |
| --- | --- | --- | --- |
| `customers` | Khách hàng | FR-CUS-01 | `sales_orders.customer_id` (new nullable column) |
| `sales_order_fees` | Phí sàn của đơn | FR-IMP-06 | `sales_orders` |
| `marketplace_imports`, `marketplace_import_rows` | Lần nhập file sàn, dòng file | FR-IMP-01, FR-IMP-05 | `sales_orders` |
| `marketplace_sku_maps` | Ghép mã hàng sàn | FR-IMP-04 | `products` |
| `returns`, `return_lines` | Phiếu trả, dòng trả | FR-RET-01 – FR-RET-05 | `sales_order_lines`; new source column on `cost_layers` and `stock_movements` |
| `stock_adjustments` | Phiếu điều chỉnh tồn | FR-WH-04 | new source column on `cost_layers` and `stock_movements` |
| `count_sessions`, `count_session_lines`, `count_scans` | Phiên kiểm kê, dòng, lượt quét | FR-CNT-01 – FR-CNT-04 | `stock_adjustments` |
| `outbox_messages` | Hàng đợi gửi đi | FR-CUS-05 | — |
