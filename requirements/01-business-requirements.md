# 01 – Business Requirements (Yêu cầu nghiệp vụ)

Business requirements describe the **results the shop wants**, not features. Every feature in later documents must serve at least one BR (see [06-traceability.md](06-traceability.md)).

## 1. Background (Bối cảnh)

A small shop sells around 1,000 products in store, by chat and on two online marketplaces. Goods come from overseas suppliers in lots, so each lot has shipping, import tax and customs fees on top of the purchase price.

Today the shop runs on spreadsheets.

| # | Problem today | Vấn đề hiện tại (VI) | Effect |
| --- | --- | --- | --- |
| P-01 | Stock lives in several spreadsheets | Tồn kho nằm ở nhiều file | Nobody trusts the numbers; items run out unexpectedly |
| P-02 | Unit cost = purchase price only | Giá vốn chỉ tính giá mua | Shipping and tax are forgotten, so profit looks higher than it is |
| P-03 | Marketplace fees are not linked to orders | Phí sàn không gắn với đơn | The owner cannot tell which orders lose money |
| P-04 | Two people can sell the last unit | Hai người bán cùng một món cuối | Cancelled orders, bad reviews |
| P-05 | Marketplace orders are retyped by hand | Gõ lại đơn sàn bằng tay | Slow, typos, the same order entered twice |
| P-06 | Returned parcels sit in a corner | Hàng trả để một góc | Some are resold broken, some are lost |
| P-07 | Counting stock means paper and a full day | Kiểm kho bằng giấy, mất cả ngày | Counts are rare, errors pile up |
| P-08 | Everyone can edit everything, no history | Ai cũng sửa được, không lưu vết | Mistakes cannot be traced or undone |
| P-09 | Reordering is guesswork | Nhập hàng theo cảm tính | Too much slow stock, best sellers run out |
| P-10 | Customer contacts are scattered | Thông tin khách rải rác | No way to reach repeat customers with permission |

## 2. Stakeholders (Các bên liên quan)

| Stakeholder | Tên (VI) | Interest |
| --- | --- | --- |
| Owner | Chủ shop | True profit, cash in stock, control over staff actions |
| Warehouse staff | Nhân viên kho | Fast receiving, picking and counting with few mistakes |
| Sales staff | Nhân viên bán hàng | Quick orders, no overselling, no retyping |
| Customer | Khách hàng | Gets the right item; receives marketing only if they agreed |

## 3. Business requirements (Yêu cầu nghiệp vụ)

| ID | Business requirement | Tên (VI) | Description | Success measure | Priority |
| --- | --- | --- | --- | --- | --- |
| BR-01 | Accurate stock | Biết chính xác tồn kho | Stock per product and warehouse is always known from one place, and every change has a reason. Solves P-01. | After a stock count, variance is ≤ 1% of units counted | Must |
| BR-02 | True unit cost | Biết giá vốn thật | Unit cost includes purchase price plus a fair share of shipping, import tax and fees, and cost of goods sold follows FIFO. Solves P-02. | Stock value report equals the sum of cost layers; each posted lot allocates exactly its extra costs | Must |
| BR-03 | Profit per order and per period | Biết lãi từng đơn và theo kỳ | The owner sees revenue, cost, marketplace fees and profit for each order and each period. Solves P-03. | Profit of any order visible in ≤ 2 clicks; monthly profit report without spreadsheets | Must |
| BR-04 | No overselling | Không bán vượt tồn | An order can only be confirmed when the stock exists, even when several people sell at once. Solves P-04. | 0 confirmed orders without stock | Must |
| BR-05 | Marketplace orders without retyping or duplicates | Đưa đơn sàn vào không gõ lại, không trùng | Orders arrive from the marketplace file; importing the same file again changes nothing. Solves P-05. | Daily import of 200 orders takes < 5 minutes of staff time; 0 duplicates | Must |
| BR-06 | Controlled returns | Xử lý hàng trả có kiểm soát | Every returned item is held, inspected, then restocked or written off. Solves P-06. | Every return gets a QC decision within 3 days; no returned unit is sold before QC | Must |
| BR-07 | Fast warehouse work with phone scanning | Làm việc kho nhanh bằng quét mã | Receiving, picking and counting are done by scanning barcodes with a phone. Solves P-07. | One person counts 500 units in < 30 minutes | Must |
| BR-08 | Access control and traceability | Phân quyền và truy vết | Each person only sees and does what their role allows, and every change is recorded. Solves P-08. | Sales staff cannot see any cost or profit figure; 100% of write actions appear in the audit log | Must |
| BR-09 | Data-based reordering | Nhập hàng dựa trên số liệu | The owner sees best sellers, slow movers and a reorder suggestion. Solves P-09. | A reorder list can be produced every week from the system | Should |
| BR-10 | Customer list and consented contact | Danh sách khách và chỉ liên hệ khi được đồng ý | Customers are kept in one list with their history; marketing email goes only to those who confirmed. Solves P-10. | 0 marketing emails sent without a confirmed opt-in | Could |

## 4. Core business flow (Luồng nghiệp vụ chính)

```mermaid
flowchart LR
    A[Purchase lot<br/>Lô nhập] -->|post: stock + cost layers| B[(Stock<br/>Tồn kho)]
    B -->|confirm: reserve| C[Sales order<br/>Đơn bán]
    M[Marketplace file<br/>File đơn sàn] -->|import| C
    C -->|ship: FIFO cost| D[Shipped<br/>Đã xuất]
    D -->|customer returns| E[Return hold<br/>Kho chờ kiểm]
    E -->|QC: restock| B
    E -->|QC: write off| F[Loss<br/>Hủy hàng]
    G[Stock count<br/>Kiểm kê] -->|approved adjustment| B
```

## 5. Constraints (Ràng buộc)

| ID | Constraint | Ràng buộc (VI) |
| --- | --- | --- |
| C-01 | One developer, part time | Một người làm, bán thời gian |
| C-02 | Budget zero: free tiers and open-source only | Không tốn tiền: chỉ dùng gói miễn phí và mã nguồn mở |
| C-03 | Development on Windows, testing on iPhone, no Mac | Lập trình trên Windows, thử trên iPhone, không có Mac |
| C-04 | Stack fixed: ASP.NET Core, PostgreSQL, React, React Native (Expo) | Công nghệ đã chọn cố định |
| C-05 | All data fictional; nothing copied from any real company | Dữ liệu giả hoàn toàn, không lấy từ công ty thật |
