# 02 – Functional Requirements (Yêu cầu chức năng)

Functional requirements say **what the system must do**. Each one links to the business requirement(s) it serves (column **BR**). Business rules (section 13) hold the exact calculations and checks that several FRs share.

## 1. Modules (Phân hệ)

| Code | Module | Tên (VI) | Covers |
| --- | --- | --- | --- |
| AUTH | Access & users | Đăng nhập & người dùng | Sign-in, sessions, users, roles |
| PRD | Products | Sản phẩm | Catalog, barcodes, product import |
| WH | Warehouses & stock | Kho & tồn kho | Warehouses, stock levels, movement ledger, adjustments |
| PUR | Purchasing & landed cost | Nhập hàng & giá vốn | Suppliers, purchase lots, extra costs, posting |
| ORD | Sales orders | Đơn bán | Draft, confirm, pick, ship, cancel, order profit |
| IMP | Marketplace import | Nhập đơn từ sàn | CSV upload, preview, idempotent apply, SKU mapping |
| RET | Returns | Trả hàng | Return requests, return hold, QC, refunds |
| CNT | Stock count | Kiểm kê | Count sessions, scanning, variance, approval |
| RPT | Reports | Báo cáo | Sales & profit, best/slow sellers, reorder, stock value |
| AUD | Audit | Nhật ký | Audit log of every write |
| NTF | Notifications | Thông báo | In-app alerts |
| CUS | Customers & consent | Khách hàng & đồng ý nhận tin | Customer list, history, double opt-in email |

## 2. AUTH – Access & users (Đăng nhập & người dùng)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-AUTH-01 | Sign in with email and password | Đăng nhập bằng email và mật khẩu | Returns a short-lived access token and a refresh token. Same API for web and mobile. | Must | BR-08 |
| FR-AUTH-02 | Refresh session and sign out | Làm mới phiên và đăng xuất | Refresh token is rotated on every use; sign-out revokes it. | Must | BR-08 |
| FR-AUTH-03 | Manage users | Quản lý người dùng | Owner creates a user (name, email, one role, temporary password), changes the role, deactivates. A new user must change the password at first sign-in. | Must | BR-08 |
| FR-AUTH-04 | Enforce role permissions | Áp quyền theo vai trò | Every API call is checked on the server against the permission matrix (section 15). Hiding a button is not enough. | Must | BR-08 |
| FR-AUTH-05 | Lock after failed sign-ins | Khóa tạm khi đăng nhập sai nhiều lần | 5 failures within 15 minutes lock the account for 15 minutes. | Should | BR-08 |
| FR-AUTH-06 | Change own password | Đổi mật khẩu | Requires the current password; revokes other sessions. | Should | BR-08 |

## 3. PRD – Products (Sản phẩm)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-PRD-01 | Create and edit products | Tạo và sửa sản phẩm | Fields: SKU (unique), name, barcode (unique, optional), unit, selling price, weight (g), low-stock threshold, status Active/Inactive. Only the Owner sets the selling price; a product without one cannot be added to a manual order. | Must | BR-01 |
| FR-PRD-02 | Search products | Tìm sản phẩm | By SKU, name or barcode; paged list; filter by status. | Must | BR-01 |
| FR-PRD-03 | Look up a product by scanning | Tra sản phẩm bằng quét mã | Mobile camera scan returns product and available stock per warehouse. | Must | BR-07 |
| FR-PRD-04 | Deactivate instead of delete | Ngừng bán thay vì xóa | A product with any history cannot be deleted, only set Inactive. Inactive products cannot be added to new orders or lots. | Must | BR-01 |
| FR-PRD-05 | Import products from CSV | Nhập sản phẩm từ CSV | Create or update by SKU. Preview shows errors per row; apply only when the file has no errors. | Should | BR-01 |

## 4. WH – Warehouses & stock (Kho & tồn kho)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-WH-01 | Manage warehouses | Quản lý kho | Code, name, type: Sellable, Return hold, Damaged. At least one active warehouse of each type always exists. A warehouse is switched off, not deleted, and its type cannot change. | Must | BR-01, BR-06 |
| FR-WH-02 | View stock levels | Xem tồn kho | Per product and warehouse: on hand, reserved, available (RULE-01, RULE-02). | Must | BR-01, BR-04 |
| FR-WH-03 | View stock movement history | Xem lịch sử biến động tồn | Ledger per product: time, warehouse, on-hand and reserved change, value change (Owner only), reason, source document, user. Read-only (RULE-12). | Must | BR-01, BR-08 |
| FR-WH-04 | Manual stock adjustment | Điều chỉnh tồn thủ công | Product, warehouse, quantity +/−, reason code (Damaged, Found, Lost, Other) and note. Posted only after Owner approval (RULE-11). | Must | BR-01, BR-08 |
| FR-WH-05 | Transfer between warehouses | Chuyển kho | Moves units and their cost layers from one warehouse to another in one step. | Could | BR-01 |

## 5. PUR – Purchasing & landed cost (Nhập hàng & giá vốn)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-PUR-01 | Manage suppliers | Quản lý nhà cung cấp | Name, contact person, phone, email, note. | Should | BR-02 |
| FR-PUR-02 | Create a purchase lot | Tạo lô nhập | Draft with supplier, destination warehouse (Sellable), invoice number, invoice date, lines (product, quantity, unit purchase price). Warehouse can create the draft and enter the quantities; only the Owner sees and enters purchase prices. | Must | BR-02 |
| FR-PUR-03 | Add extra costs to a lot | Thêm chi phí phụ cho lô | Cost lines: type (Shipping, Import tax, Customs fee, Other), amount, note. | Must | BR-02 |
| FR-PUR-04 | Allocate extra costs | Phân bổ chi phí phụ | By line value (default) or by quantity. Shows allocated amount and unit landed cost per line before posting (RULE-03). | Must | BR-02 |
| FR-PUR-05 | Receiving check by scanning | Kiểm nhận hàng bằng quét mã | Warehouse scans items against the draft lot; shows expected vs scanned per line and highlights differences. | Should | BR-07 |
| FR-PUR-06 | Post a lot | Ghi sổ lô nhập | Creates one cost layer per line, increases on hand, writes movements; the lot becomes read-only (RULE-13). Owner only, and every line needs a purchase price. | Must | BR-01, BR-02 |
| FR-PUR-07 | Attach documents to a lot | Đính kèm chứng từ cho lô | PDF or image, max 5 MB each. | Could | BR-08 |
| FR-PUR-08 | Add a late cost to a posted lot | Thêm chi phí về muộn | Re-values units still in stock; the share for units already sold is booked as a COGS adjustment. | Could | BR-02 |

## 6. ORD – Sales orders (Đơn bán)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-ORD-01 | Create a draft order | Tạo đơn nháp | Channel (Manual, Marketplace A, Marketplace B), optional customer, warehouse, lines (product, quantity, unit price defaulted from product, line discount), order discount, shipping fee charged. A draft does not touch stock. | Must | BR-03 |
| FR-ORD-02 | Edit a draft order | Sửa đơn nháp | All fields editable while Draft; totals recalculated on every change. | Must | BR-03 |
| FR-ORD-03 | Confirm an order | Xác nhận đơn | Reserves stock for every line in the order's warehouse, all lines or none (RULE-05). | Must | BR-04 |
| FR-ORD-04 | Ship an order | Xuất kho đơn hàng | Decreases on hand and reserved, consumes cost layers FIFO, stores COGS per line (RULE-04). | Must | BR-01, BR-02, BR-03 |
| FR-ORD-05 | Pick by scanning | Soạn hàng bằng quét mã | Mobile pick list of confirmed orders; scanning ticks items; wrong or extra items raise a warning. | Should | BR-07 |
| FR-ORD-06 | Cancel an order | Hủy đơn | Allowed in Draft or Confirmed; releases reservations; needs a reason. Shipped orders can only be returned (RULE-06). | Must | BR-04 |
| FR-ORD-07 | Complete an order | Hoàn tất đơn | Marks a shipped order as delivered. No stock effect. | Should | BR-03 |
| FR-ORD-08 | List and filter orders | Danh sách và lọc đơn | Filter by status, channel, date range; search by order number, external order ID, customer; paged. | Must | BR-03 |
| FR-ORD-09 | Show order profit | Xem lãi theo đơn | Revenue, COGS, marketplace fees, refunds, profit, margin (RULE-15). Owner only. | Must | BR-03 |

## 7. IMP – Marketplace import (Nhập đơn từ sàn)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-IMP-01 | Upload a marketplace order file | Tải lên file đơn sàn | CSV in the project's own format (D-02), max 5 MB; channel chosen at upload. | Must | BR-05 |
| FR-IMP-02 | Never create duplicates | Không tạo đơn trùng | Key = channel + external order ID. Importing the same file twice changes nothing (RULE-09). | Must | BR-05 |
| FR-IMP-03 | Map marketplace statuses | Ánh xạ trạng thái sàn | File status → system status with the matching stock effect; only forward moves (RULE-08). | Must | BR-04, BR-05 |
| FR-IMP-04 | Map marketplace SKUs | Ghép mã hàng của sàn | External SKU → product, saved once and reused. An order with an unmapped SKU is not imported and is listed as an error. | Must | BR-05 |
| FR-IMP-05 | Preview and summary | Xem trước và báo cáo kết quả | Preview counts New / Status change / Unchanged / Needs review / Error before anything is written; the final summary is downloadable as CSV. | Must | BR-05 |
| FR-IMP-06 | Record marketplace fees | Ghi phí sàn | Fee columns in the file (commission, payment fee, other) are stored per order. | Must | BR-03 |

## 8. RET – Returns (Trả hàng)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-RET-01 | Create a return | Tạo phiếu trả hàng | For a Shipped or Completed order; choose lines and quantities (≤ shipped − already returned) and a reason. | Must | BR-06 |
| FR-RET-02 | Receive a return into hold | Nhận hàng trả vào kho chờ | Units go into a Return hold warehouse and are never available for sale there. | Must | BR-06 |
| FR-RET-03 | Inspect returned items | Kiểm tra hàng trả (QC) | Per line: Restock or Write off, with a note. | Must | BR-06 |
| FR-RET-04 | Restock or write off | Nhập lại kho hoặc hủy | Restock moves units to the order's sellable warehouse at their original unit cost; write off records the loss (RULE-10). | Must | BR-02, BR-06 |
| FR-RET-05 | Record refund amount | Ghi số tiền hoàn | Amount refunded to the customer; used in profit. No payment is processed. | Should | BR-03 |
| FR-RET-06 | Warn about overdue QC | Cảnh báo quá hạn kiểm hàng | A return Received for more than 3 days without a full QC decision is flagged. | Could | BR-06 |

## 9. CNT – Stock count (Kiểm kê)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-CNT-01 | Start a count session | Mở phiên kiểm kê | For one warehouse, all products or a selection. Records the start time and system quantity per product. | Must | BR-01, BR-07 |
| FR-CNT-02 | Count by scanning | Đếm bằng quét mã | Each scan adds 1; quantity can also be typed. Several phones can count the same session; counts add up. | Must | BR-07 |
| FR-CNT-03 | Show variances | Báo cáo chênh lệch | Counted vs system quantity and the value of the difference; products that moved during the count are flagged (RULE-16). | Must | BR-01 |
| FR-CNT-04 | Approve a count | Duyệt kết quả kiểm kê | Owner approves; one adjustment per variance line is posted (RULE-11). Owner can reject back to counting. | Must | BR-01, BR-08 |

## 10. RPT – Reports (Báo cáo)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-RPT-01 | Sales and profit report | Báo cáo doanh thu và lãi | By period and channel: orders, units, revenue, COGS, fees, refunds, profit, margin; by day/week/month. Cost and profit columns for Owner only. | Must | BR-03 |
| FR-RPT-02 | Best sellers | Hàng bán chạy | Top products by units and by profit in a period. | Should | BR-09 |
| FR-RPT-03 | Slow movers | Hàng tồn lâu | Products with stock, days since last sale, stock value. | Should | BR-09 |
| FR-RPT-04 | Reorder suggestion | Gợi ý nhập hàng | Suggested quantity = average daily sales × (lead time + safety days) − available. Lead time and safety days are settings. | Could | BR-09 |
| FR-RPT-05 | Stock valuation | Giá trị tồn kho | Value of stock per product and warehouse = sum of remaining cost layers. Owner only. | Must | BR-02 |
| FR-RPT-06 | Export to CSV | Xuất báo cáo ra CSV | Every report can be downloaded as CSV (NFR-SEC-07). | Should | BR-03 |

## 11. AUD – Audit (Nhật ký)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-AUD-01 | Record every write action | Ghi lại mọi thao tác ghi | User, time, action, entity type and ID, short before/after summary, request ID. Append-only. | Must | BR-08 |
| FR-AUD-02 | Search the audit log | Tra cứu nhật ký | Owner filters by user, entity, action, date range. | Should | BR-08 |

## 12. NTF and CUS – Notifications, customers & consent (Thông báo, khách hàng & đồng ý nhận tin)

| ID | Requirement | Tên (VI) | Details | Priority | BR |
| --- | --- | --- | --- | --- | --- |
| FR-NTF-01 | In-app alerts | Thông báo trong ứng dụng | Low stock (available ≤ threshold) and overdue QC alerts, pushed live to signed-in users with the right role. | Could | BR-06, BR-09 |
| FR-CUS-01 | Manage customers | Quản lý khách hàng | Name, phone, email (phone and email each unique), note, status Active/Inactive. Only these personal fields. | Should | BR-10 |
| FR-CUS-02 | Customer purchase history | Lịch sử mua của khách | Number of orders, total spent, last order, list of orders. | Should | BR-10 |
| FR-CUS-03 | Email opt-in with double confirmation | Đăng ký nhận tin xác nhận 2 bước | Sends a confirmation link (valid 7 days); the customer is Subscribed only after clicking it. | Could | BR-10 |
| FR-CUS-04 | Unsubscribe | Hủy đăng ký nhận tin | Every marketing email has an unsubscribe link that works at once. | Could | BR-10 |
| FR-CUS-05 | Send email through an outbox | Gửi email qua hàng đợi | Emails are written to an outbox table and sent by a background worker with retries. | Could | BR-10 |

## 13. Business rules (Quy tắc nghiệp vụ)

| ID | Rule | Tên (VI) | Details | Used by |
| --- | --- | --- | --- | --- |
| RULE-01 | Available stock | Tồn có thể bán | Available = On hand − Reserved. Available can never be negative. | FR-WH-02, FR-ORD-03 |
| RULE-02 | Only sellable warehouses sell | Chỉ kho bán được mới bán | Orders reserve and ship from Sellable warehouses only. Return hold and Damaged stock is never available. | FR-WH-02, FR-RET-02 |
| RULE-03 | Landed cost allocation | Phân bổ giá vốn nhập kho | Share of a line = line amount ÷ total of line amounts (by value) or line quantity ÷ total quantity (by quantity). Each allocation is rounded **down** to whole VND; the last line takes the remainder so the total equals the extra costs exactly and no line ever gets a negative share. If every line amount is 0, "by value" falls back to "by quantity". Unit landed cost = (line amount + allocated cost) ÷ quantity, kept with 4 decimals. *Example:* 3 lines of 100,000 each, extra costs 100,000 → 33,333 + 33,333 + 33,334. | FR-PUR-04, FR-PUR-06 |
| RULE-04 | FIFO cost of goods sold | Giá vốn theo FIFO | Shipping takes units from the oldest cost layer (by posting time) of that product in that warehouse first. COGS = Σ (units taken × layer unit cost). *Example:* layers 5 @ 110,000 then 10 @ 120,000; ship 7 → 5 × 110,000 + 2 × 120,000 = 790,000. | FR-ORD-04, FR-WH-04 |
| RULE-05 | Confirm is all or nothing | Xác nhận: đủ hết hoặc không giữ gì | If any line lacks available stock, nothing is reserved and the error lists every short line with the available quantity. | FR-ORD-03 |
| RULE-06 | Cancel vs return | Hủy và trả hàng | Draft and Confirmed orders can be cancelled (reservations released). Shipped and Completed orders cannot; they go through a return. | FR-ORD-06, FR-RET-01 |
| RULE-07 | Forward-only order status | Trạng thái đơn chỉ đi tới | Allowed moves only: see section 14.1. Any other move is rejected. | FR-ORD-03, FR-ORD-04, FR-ORD-06, FR-ORD-07 |
| RULE-08 | Marketplace status mapping | Ánh xạ trạng thái sàn | File statuses map as in section 14.5. A file status that would move an order backwards, or conflicts with its current status, is not applied and the order is marked *Needs review*. | FR-IMP-03 |
| RULE-09 | Import idempotency | Nhập file không tạo trùng | Key = channel + external order ID. Same data → Unchanged. New forward status → applied. Changed lines on an order that is already Confirmed or later → *Needs review*, never edited automatically. | FR-IMP-02 |
| RULE-10 | Return cost | Giá vốn hàng trả | Returned quantity ≤ shipped − already returned. Restocked units get a new cost layer at the line's original unit COGS (line COGS ÷ units shipped). Written-off units: loss = units × original unit COGS. | FR-RET-01, FR-RET-04 |
| RULE-11 | Adjustment cost | Giá vốn khi điều chỉnh | Upward: new cost layer at the product's last landed unit cost; if the product was never purchased, the Owner enters the cost. Downward: consumes cost layers FIFO, value booked as inventory loss. Every adjustment needs Owner approval. | FR-WH-04, FR-CNT-04 |
| RULE-12 | Movement ledger | Sổ biến động tồn | Every change of on hand or reserved writes exactly one movement row per product and warehouse, in the same transaction as the change. A row holds the on-hand change, the reserved change and the cost value change (+ when cost layers are created, − when they are consumed). So on hand, reserved and stock value can each be rebuilt by summing the ledger. | FR-WH-03 |
| RULE-13 | Posted documents are locked | Chứng từ đã ghi sổ thì khóa | Posted lots, shipped orders and approved counts are never edited. Corrections are new documents: return, adjustment, late cost. | FR-PUR-06, FR-ORD-04, FR-CNT-04 |
| RULE-14 | Money and quantities | Tiền và số lượng | Currency VND. Document amounts in whole VND; unit costs with 4 decimals; quantities are whole numbers > 0. | All |
| RULE-15 | Order profit | Lãi của đơn | Profit = (goods revenue − discounts) − COGS − marketplace fees − refunds + COGS of restocked units. Shipping fee charged to the customer is excluded (D-06). Margin = profit ÷ (goods revenue − discounts). | FR-ORD-09, FR-RPT-01 |
| RULE-16 | Movement during a count | Biến động tồn khi đang kiểm kê | If a product's stock moved after the session started, its variance is flagged; the Owner must recount it or confirm the counted quantity before approving. | FR-CNT-03, FR-CNT-04 |

## 14. Statuses (Trạng thái)

### 14.1 Sales order (Đơn bán)

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> Confirmed: confirm (reserve)
    Draft --> Cancelled: cancel
    Confirmed --> Shipped: ship (deduct, FIFO COGS)
    Confirmed --> Cancelled: cancel (release)
    Shipped --> Completed: mark delivered
    Shipped --> [*]
    Completed --> [*]
    Cancelled --> [*]
```

| Status | Trạng thái (VI) | Stock effect when entering |
| --- | --- | --- |
| Draft | Nháp | None |
| Confirmed | Đã xác nhận | Reserved + qty |
| Shipped | Đã xuất kho | On hand − qty, Reserved − qty, COGS recorded |
| Completed | Hoàn tất | None |
| Cancelled | Đã hủy | Reserved − qty if it was Confirmed |

### 14.2 Purchase lot (Lô nhập)

| Status | Trạng thái (VI) | Meaning |
| --- | --- | --- |
| Draft | Nháp | Editable; costs allocated live; receiving check possible |
| Posted | Đã ghi sổ | Stock and cost layers created; read-only |
| Cancelled | Đã hủy | Draft abandoned; no stock effect |

### 14.3 Return (Phiếu trả hàng)

| Status | Trạng thái (VI) | Meaning |
| --- | --- | --- |
| Requested | Đã tạo | Waiting for the parcel; can be cancelled |
| Received | Đã nhận | Units in Return hold |
| Closed | Đã xử lý xong | Every line restocked or written off |
| Cancelled | Đã hủy | Parcel never arrived; only from Requested |

### 14.4 Count session (Phiên kiểm kê)

| Status | Trạng thái (VI) | Meaning |
| --- | --- | --- |
| Counting | Đang đếm | Scans accepted |
| Submitted | Chờ duyệt | Variance list ready; no more scans |
| Approved | Đã duyệt | Adjustments posted; read-only |
| Cancelled | Đã hủy | Abandoned; no stock effect |

Rejecting a Submitted session sends it back to Counting.

### 14.5 Marketplace status mapping (Ánh xạ trạng thái sàn)

| File status | Trạng thái trên file (VI) | System result |
| --- | --- | --- |
| UNPAID | Chưa thanh toán | Not imported yet (skipped, counted in summary) |
| TO_SHIP | Chờ giao | Confirmed (reserve). Not enough stock → created as Draft and marked *Needs review* |
| SHIPPED | Đang giao | Shipped (FIFO COGS) |
| COMPLETED | Đã giao | Completed (shipped first if it was not) |
| CANCELLED | Đã hủy | Cancelled if Draft/Confirmed; *Needs review* if already Shipped |
| RETURNED | Trả hàng | *Needs review*; staff creates the return manually (FR-RET-01) |

## 15. Permission matrix (Ma trận phân quyền)

✓ = allowed, — = not allowed. Checked on the server (FR-AUTH-04).

| Capability | Quyền (VI) | Owner | Warehouse | Sales |
| --- | --- | --- | --- | --- |
| Manage users and roles | Quản lý người dùng | ✓ | — | — |
| View products and stock quantities | Xem sản phẩm và số tồn | ✓ | ✓ | ✓ |
| Create and edit warehouses | Tạo, sửa kho | ✓ | — | — |
| Create and edit products, except the price | Tạo, sửa sản phẩm, trừ giá bán | ✓ | ✓ | — |
| Set selling prices | Đặt, sửa giá bán | ✓ | — | — |
| View suppliers | Xem nhà cung cấp | ✓ | ✓ | — |
| Create and edit suppliers | Tạo, sửa nhà cung cấp | ✓ | — | — |
| See any cost, COGS, profit or stock value | Xem giá vốn, lãi, giá trị tồn | ✓ | — | — |
| Create draft lots: supplier, products, quantities | Tạo lô nhập nháp: nhà cung cấp, sản phẩm, số lượng | ✓ | ✓ | — |
| Enter purchase prices and extra costs; post lots | Nhập giá mua, chi phí phụ; ghi sổ lô | ✓ | — | — |
| Receiving check by scanning | Kiểm nhận hàng | ✓ | ✓ | — |
| Create, edit, confirm, cancel orders | Tạo, sửa, xác nhận, hủy đơn | ✓ | — | ✓ |
| Pick and ship orders | Soạn và xuất đơn | ✓ | ✓ | — |
| Mark a shipped order Completed | Đánh dấu đơn hoàn tất | ✓ | ✓ | ✓ |
| Import marketplace orders, map SKUs | Nhập đơn sàn, ghép mã | ✓ | — | ✓ |
| Create and cancel returns, record refunds | Tạo, hủy phiếu trả, ghi hoàn tiền | ✓ | — | ✓ |
| Receive returns and QC | Nhận hàng trả, kiểm QC | ✓ | ✓ | — |
| Count stock | Đếm kiểm kê | ✓ | ✓ | — |
| Request a manual adjustment | Đề nghị điều chỉnh tồn | ✓ | ✓ | — |
| Approve adjustments and counts | Duyệt điều chỉnh, kiểm kê | ✓ | — | — |
| Sales report without cost | Báo cáo bán hàng không có giá vốn | ✓ | — | ✓ |
| View the audit log | Xem nhật ký thao tác | ✓ | — | — |
| Manage customers | Quản lý khách hàng | ✓ | — | ✓ |

Applying a marketplace file can confirm, ship or cancel orders (RULE-08). That is a system action started by the importing user, so Sales needs no "ship" permission for it. Each change is still in the audit log, with that user and the import as its source.
