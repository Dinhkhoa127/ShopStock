# ShopStock – Requirements (v0.1, draft)

This folder says **what** ShopStock must do and **why**, before any code is written.

## 1. How to read (Cách đọc)

| # | Document | Tên (VI) | Answers the question |
| --- | --- | --- | --- |
| 1 | [01-business-requirements.md](01-business-requirements.md) | Yêu cầu nghiệp vụ (BR) | Why does the shop need this system? Which business results count as success? |
| 2 | [02-functional-requirements.md](02-functional-requirements.md) | Yêu cầu chức năng (FR) | What exactly must the system do? Also holds the business rules, statuses and the permission matrix. |
| 3 | [03-user-stories.md](03-user-stories.md) | Câu chuyện người dùng (US) | Who wants each feature, why, and how do we test that it is done (acceptance criteria)? |
| 4 | [04-use-cases.md](04-use-cases.md) | Ca sử dụng (UC) | Step by step, how do a user and the system work together for one goal, including errors? |
| 5 | [05-non-functional-requirements.md](05-non-functional-requirements.md) | Yêu cầu phi chức năng (NFR) | How well must it work: security, speed, reliability, maintainability? |
| 6 | [06-traceability.md](06-traceability.md) | Ma trận truy vết | Which FR, US and UC serve each BR? Generated from the other files. |

How the documents connect, using one example:

| Level | Tên (VI) | Example |
| --- | --- | --- |
| BR (why) | Vì sao | BR-04 Prevent overselling |
| FR (what) | Làm gì | FR-ORD-03 Confirming an order reserves stock, all lines or none |
| US (who, done when) | Ai cần, khi nào xong | US-14 As a sales staff member I can confirm an order only when stock is enough |
| UC (how, step by step) | Từng bước | UC-03 Create and confirm a sales order, incl. "two people take the last unit at once" |
| NFR (how well) | Tốt tới mức nào | NFR-REL-02 Parallel requests never make available stock negative |

## 2. ID and priority conventions (Quy ước mã và độ ưu tiên)

| Prefix | Tên (VI) | Format | Example |
| --- | --- | --- | --- |
| BR | Yêu cầu nghiệp vụ | `BR-nn` | BR-02 |
| FR | Yêu cầu chức năng | `FR-<module>-nn` | FR-PUR-04 |
| RULE | Quy tắc nghiệp vụ | `RULE-nn` | RULE-04 |
| US | Câu chuyện người dùng | `US-nn` | US-14 |
| UC | Ca sử dụng | `UC-nn` | UC-06 |
| NFR | Yêu cầu phi chức năng | `NFR-<area>-nn` | NFR-SEC-03 |
| A | Giả định | `A-nn` | A-02 |
| D | Quyết định cần chốt | `D-nn` | D-03 |

IDs never change once published. A removed requirement keeps its ID and is marked *Withdrawn*.

| Priority | Tên (VI) | Meaning | Release |
| --- | --- | --- | --- |
| Must | Bắt buộc | The MVP is useless without it | MVP |
| Should | Nên có | Important, built right after the MVP core works | R2 |
| Could | Có thì tốt | Nice to have, a stretch goal | R3 |
| Won't | Không làm lúc này | Out of scope for now (see section 5) | — |

## 3. Roles (Vai trò)

| Role | Tên (VI) | Who | Main jobs |
| --- | --- | --- | --- |
| Owner | Chủ shop | The shop owner, 1–2 people | Users, purchasing and costs, approvals, profit reports |
| Warehouse | Nhân viên kho | Staff handling goods | Receiving, picking and shipping, returns QC, stock counts |
| Sales | Nhân viên bán hàng | Staff talking to customers | Customers, orders, marketplace import, creating returns |
| Customer | Khách hàng | A buyer (only in R3) | Confirms or cancels the email subscription |
| System | Hệ thống | Background worker | Sends emails, raises alerts |

## 4. Glossary (Thuật ngữ)

| Term | Thuật ngữ (VI) | Meaning |
| --- | --- | --- |
| SKU | Mã hàng | Stock Keeping Unit: unique code for one sellable item. Each size/colour is its own SKU. |
| Barcode | Mã vạch | Printed code scanned by the phone: EAN-13, Code 128 or QR. |
| Warehouse | Kho | A place that holds stock. Types: Sellable, Return hold, Damaged. |
| On hand | Tồn thực tế | Units in a warehouse according to the system. |
| Reserved | Đang giữ | Units promised to confirmed orders, not shipped yet. |
| Available | Có thể bán | On hand − Reserved. What sales can still promise. |
| Supplier | Nhà cung cấp | Who sells goods to the shop. |
| Purchase lot | Lô nhập | One delivery from a supplier, with its invoice and extra costs. |
| Extra cost | Chi phí phụ | Shipping, import tax, customs fee… paid to bring a lot in. |
| Landed cost | Giá vốn nhập kho | Purchase price + share of extra costs, per unit. |
| Cost layer | Lớp giá vốn | A quantity of one product held at one unit cost, created when a lot is posted (or by a restock / upward adjustment). |
| FIFO | Nhập trước xuất trước | First In, First Out: shipping uses the oldest cost layer first. |
| COGS | Giá vốn hàng bán | Cost of Goods Sold: cost of the units shipped, computed by FIFO. |
| Posting | Ghi sổ | Making a document final: it changes stock/cost and is then locked. |
| Stock movement | Biến động tồn | One ledger row per stock change, with reason and source document. Never edited. |
| Adjustment | Điều chỉnh tồn | A stock change not caused by purchase, sale or return, e.g. a count difference. |
| Marketplace | Sàn thương mại điện tử | External sales channel (fictional "Marketplace A/B") whose orders arrive as a CSV file. |
| External order ID | Mã đơn trên sàn | Order number given by the marketplace. Channel + external order ID identify one order. |
| Idempotent | Lặp lại không đổi kết quả | Doing the same action twice gives the same result as doing it once (no duplicates). |
| Return hold | Kho chờ kiểm hàng trả | Where returned items wait for QC. Never sellable. |
| QC | Kiểm tra chất lượng | Inspecting a returned item and deciding Restock or Write off. |
| Write off | Hủy hàng | Removing unusable units; their cost becomes a loss. |
| Stock count | Kiểm kê | Counting real units on the shelf and correcting the system. |
| Variance | Chênh lệch | Counted quantity − system quantity. |
| Audit log | Nhật ký thao tác | Who did what and when. Never edited. |
| Double opt-in | Xác nhận đăng ký 2 bước | A customer subscribes, then clicks a link in an email to confirm. |
| Outbox | Hàng đợi gửi đi | Table where messages wait for a background worker, so a crash never loses them. |
| MVP | Bản tối thiểu dùng được | Minimum Viable Product: the smallest version that is useful. |

## 5. Scope (Phạm vi)

**In scope (MVP):** users and roles, products, warehouses and stock, purchase lots with landed cost, sales orders with reservation and FIFO cost, marketplace order import from CSV, returns with QC, stock count by phone, profit and stock reports, audit log.

| Out of scope | Ngoài phạm vi (VI) | Why |
| --- | --- | --- |
| Online payment | Thanh toán online | Orders record amounts only |
| Shipping carrier integration (labels, tracking) | Kết nối hãng vận chuyển | Separate project; needs carrier accounts |
| Real marketplace APIs | API thật của sàn | Needs a real shop; CSV import teaches the same rules |
| Accounting, VAT e-invoices | Kế toán, hóa đơn điện tử | Different domain |
| Several companies in one system (multi-tenant) | Nhiều công ty | One shop only |
| Several currencies | Nhiều loại tiền | VND only |
| Product variant model (parent + sizes/colours) | Mô hình biến thể sản phẩm | Each variant is a separate SKU (D-01) |
| Partial shipment of one order | Giao một phần đơn | Ship whole orders (D-03) |
| Purchase orders sent to suppliers | Đơn đặt hàng gửi NCC | Only received lots are recorded |

## 6. Assumptions (Giả định)

| ID | Assumption | Giả định (VI) |
| --- | --- | --- |
| A-01 | One shop, 1–10 staff | Một shop, 1–10 nhân viên |
| A-02 | Up to 5,000 products and 50,000 orders a year | Tối đa 5.000 sản phẩm, 50.000 đơn/năm |
| A-03 | Staff use a desktop browser or an iPhone | Nhân viên dùng trình duyệt máy tính hoặc iPhone |
| A-04 | Marketplace orders are downloaded as a CSV file by staff | Đơn sàn được nhân viên tải về dạng file CSV |
| A-05 | Prices and costs are in VND, VAT is not tracked | Giá và giá vốn tính bằng VND, không theo dõi VAT |
| A-06 | Products already carry printed barcodes | Sản phẩm đã có mã vạch in sẵn |

## 7. Decisions to confirm (Quyết định cần chốt)

Each row has a default so work can start; change it here if you decide otherwise.

| ID | Question | Câu hỏi (VI) | Default |
| --- | --- | --- | --- |
| D-01 | How to model sizes/colours? | Biến thể size/màu làm sao? | One SKU per variant, no parent product |
| D-02 | Which marketplace file format? | Định dạng file đơn sàn? | Our own CSV format, one row per order line, documented in `database/samples/` |
| D-03 | Can one order ship in parts? | Một đơn giao nhiều lần được không? | No, whole order only |
| D-04 | How are extra costs split? | Chia chi phí phụ thế nào? | By line value (default) or by quantity, chosen per lot |
| D-05 | Which database? | Dùng CSDL nào? | PostgreSQL |
| D-06 | Is shipping charged to the customer part of profit? | Phí ship thu của khách có tính vào lãi không? | No, treated as pass-through |
| D-07 | Which UI language? | Giao diện tiếng gì? | Vietnamese UI; code, API and database in English |
