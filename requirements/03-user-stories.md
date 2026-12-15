# 03 – User Stories (Câu chuyện người dùng)

A user story is one small piece of value told from a user's point of view:

> **As a** <role>, **I want** <goal>, **so that** <benefit>.

Each story has **acceptance criteria** (tiêu chí chấp nhận), written as *Given / When / Then* where useful. A story is done when every criterion passes in a test.

## 1. Epics (Nhóm chức năng)

| Epic | Name | Tên (VI) | Stories |
| --- | --- | --- | --- |
| A | Access | Đăng nhập & phân quyền | US-01 – US-02 |
| B | Catalog & stock | Sản phẩm & tồn kho | US-03 – US-08 |
| C | Purchasing | Nhập hàng | US-09 – US-12 |
| D | Sales orders | Đơn bán | US-13 – US-18 |
| E | Marketplace import | Nhập đơn từ sàn | US-19 – US-21 |
| F | Returns | Trả hàng | US-22 – US-23 |
| G | Stock count | Kiểm kê | US-24 – US-25 |
| H | Reports & control | Báo cáo & kiểm soát | US-26 – US-29 |
| I | Customers | Khách hàng | US-30 – US-31 |

## 2. Story list (Danh sách)

| ID | Title | Tên (VI) | Role | Priority | FR |
| --- | --- | --- | --- | --- | --- |
| US-01 | Create staff accounts with a role | Tạo tài khoản nhân viên theo vai trò | Owner | Must | FR-AUTH-03, FR-AUTH-04 |
| US-02 | Sign in on web and phone | Đăng nhập trên web và điện thoại | All staff | Must | FR-AUTH-01, FR-AUTH-02, FR-AUTH-05, FR-AUTH-06 |
| US-03 | Add and find products | Thêm và tìm sản phẩm | Owner, Warehouse | Must | FR-PRD-01, FR-PRD-02, FR-PRD-04 |
| US-04 | Set up warehouses | Thiết lập kho | Owner | Must | FR-WH-01, FR-WH-05 |
| US-05 | Scan a barcode to see a product | Quét mã xem sản phẩm | Warehouse | Must | FR-PRD-03 |
| US-06 | Import products from CSV | Nhập sản phẩm từ CSV | Owner | Should | FR-PRD-05 |
| US-07 | See stock and its history | Xem tồn và lịch sử tồn | Owner | Must | FR-WH-02, FR-WH-03 |
| US-08 | Adjust stock with approval | Điều chỉnh tồn có duyệt | Warehouse | Must | FR-WH-04 |
| US-09 | Record a purchase lot with extra costs | Ghi lô nhập kèm chi phí | Owner, Warehouse | Must | FR-PUR-01, FR-PUR-02, FR-PUR-03, FR-PUR-04 |
| US-10 | Check received goods by scanning | Kiểm nhận hàng bằng quét mã | Warehouse | Should | FR-PUR-05 |
| US-11 | Post a lot into stock | Ghi sổ lô vào kho | Owner | Must | FR-PUR-06 |
| US-12 | Attach documents and late costs | Đính kèm chứng từ và chi phí về muộn | Owner | Could | FR-PUR-07, FR-PUR-08 |
| US-13 | Create a draft order quickly | Tạo đơn nháp nhanh | Sales | Must | FR-ORD-01, FR-ORD-02, FR-ORD-08 |
| US-14 | Confirm only when stock is enough | Chỉ xác nhận khi đủ hàng | Sales | Must | FR-ORD-03 |
| US-15 | Pick an order by scanning | Soạn đơn bằng quét mã | Warehouse | Should | FR-ORD-05 |
| US-16 | Ship an order | Xuất kho đơn hàng | Warehouse | Must | FR-ORD-04, FR-ORD-07 |
| US-17 | Cancel an order | Hủy đơn | Sales | Must | FR-ORD-06 |
| US-18 | See profit per order | Xem lãi từng đơn | Owner | Must | FR-ORD-09 |
| US-19 | Upload and preview a marketplace file | Tải lên và xem trước file đơn sàn | Sales | Must | FR-IMP-01, FR-IMP-05, FR-IMP-06 |
| US-20 | Re-import without duplicates | Nhập lại không bị trùng | Sales | Must | FR-IMP-02, FR-IMP-03 |
| US-21 | Map marketplace SKUs once | Ghép mã sàn một lần | Sales | Must | FR-IMP-04 |
| US-22 | Create a return | Tạo phiếu trả hàng | Sales | Must | FR-RET-01, FR-RET-05 |
| US-23 | Inspect returned items | Kiểm tra hàng trả | Warehouse | Must | FR-RET-02, FR-RET-03, FR-RET-04, FR-RET-06, FR-NTF-01 |
| US-24 | Count stock with my phone | Kiểm kê bằng điện thoại | Warehouse | Must | FR-CNT-01, FR-CNT-02 |
| US-25 | Review and approve a count | Duyệt kết quả kiểm kê | Owner | Must | FR-CNT-03, FR-CNT-04 |
| US-26 | Sales and profit report | Báo cáo doanh thu và lãi | Owner | Must | FR-RPT-01, FR-RPT-06 |
| US-27 | Know what to reorder | Biết nên nhập thêm gì | Owner | Should | FR-RPT-02, FR-RPT-03, FR-RPT-04, FR-NTF-01 |
| US-28 | Know the value of my stock | Biết giá trị hàng tồn | Owner | Must | FR-RPT-05 |
| US-29 | See who changed what | Xem ai đã sửa gì | Owner | Must | FR-AUD-01, FR-AUD-02 |
| US-30 | Keep customers and their history | Lưu khách và lịch sử mua | Sales | Should | FR-CUS-01, FR-CUS-02 |
| US-31 | Email only customers who confirmed | Chỉ gửi email cho khách đã xác nhận | Customer | Could | FR-CUS-03, FR-CUS-04, FR-CUS-05 |

## 3. Stories with acceptance criteria (Chi tiết và tiêu chí chấp nhận)

### Epic A – Access (Đăng nhập & phân quyền)

#### US-01 Create staff accounts with a role (Tạo tài khoản nhân viên theo vai trò)
As an **Owner**, I want to create staff accounts with one role each, so that every person only does their own job.
- Given a new email, when the Owner saves name, email, role and a temporary password, then the account exists and must change its password at first sign-in.
- An email that already exists is rejected.
- When a user is deactivated, their refresh tokens stop working at once and the current access token expires within 15 minutes.
- A Sales user calling an Owner-only API (e.g. stock value) gets HTTP 403, even with a hand-made request.
- The last active Owner cannot be deactivated or demoted.

#### US-02 Sign in on web and phone (Đăng nhập trên web và điện thoại)
As a **staff member**, I want to sign in on the web and on my phone, so that I can work at the desk or in the warehouse.
- Wrong email or wrong password both show the same message: "Email or password is incorrect".
- After 5 failures within 15 minutes the account is locked for 15 minutes (Should).
- The session renews itself silently for up to 7 days of inactivity; after that the user signs in again.
- Changing the password signs out all other sessions (Should).

### Epic B – Catalog & stock (Sản phẩm & tồn kho)

#### US-03 Add and find products (Thêm và tìm sản phẩm)
As an **Owner** or **Warehouse staff member**, I want to add products with a SKU and barcode and find them fast, so that every item can be tracked and scanned.
- A duplicate SKU or duplicate barcode is rejected with a clear message.
- Search by part of the name, SKU or barcode returns results in pages of 50.
- Only the Owner sets the selling price. A product added by Warehouse has no price until then, and an edit by Warehouse never changes it.
- A product with history cannot be deleted; it can be set Inactive and then no longer appears when adding lines to orders or lots, but still shows in old documents.

#### US-04 Set up warehouses (Thiết lập kho)
As an **Owner**, I want warehouses of type Sellable, Return hold and Damaged, so that stock for sale is never mixed with stock waiting for QC or broken stock.
- The system starts with one warehouse of each type.
- Stock in Return hold or Damaged never counts as available.
- (Could) Transferring units between warehouses moves their cost layers too, and writes two movement rows.

#### US-05 Scan a barcode to see a product (Quét mã xem sản phẩm)
As a **Warehouse staff member**, I want to scan a barcode and see the product and its stock, so that I don't search by hand.
- Given a known barcode, when it is scanned, then name, SKU and available stock per warehouse appear within 1 second.
- An unknown barcode shows "No product with this barcode" and offers a text search.
- Warehouse and Sales roles never see cost on this screen.

#### US-06 Import products from CSV (Nhập sản phẩm từ CSV)
As an **Owner**, I want to import products from a CSV file, so that I don't type 1,000 products by hand.
- Preview lists each row as Create, Update or Error (with the reason).
- Apply is only possible when there are 0 errors; then all rows are applied in one go.
- Importing the same file twice gives "0 created, 0 updated" the second time.

#### US-07 See stock and its history (Xem tồn và lịch sử tồn)
As an **Owner**, I want to see stock per warehouse and every change behind it, so that I can explain any number.
- Stock view shows on hand, reserved and available per warehouse.
- History shows every movement with time, quantity, reason, source document (clickable) and user.
- The sum of all movements equals the current on hand (checked by an automated test).

#### US-08 Adjust stock with approval (Điều chỉnh tồn có duyệt)
As a **Warehouse staff member**, I want to request a stock correction with a reason, so that the system matches the shelf without anyone changing numbers silently.
- A request needs product, warehouse, quantity +/−, reason code and note; it has no effect until approved.
- When the Owner approves, the adjustment is posted with the cost rule RULE-11 and appears in history.
- A downward adjustment larger than on hand is rejected.

### Epic C – Purchasing (Nhập hàng)

#### US-09 Record a purchase lot with extra costs (Ghi lô nhập kèm chi phí)
As an **Owner**, I want to record a purchase lot with its shipping, tax and fees, so that I know the real cost of each unit.
- Given lines A: 10 × 100,000 and B: 5 × 200,000 and shipping 200,000 allocated by value, then A gets 100,000, B gets 100,000, unit landed cost A = 110,000, B = 220,000.
- The total allocated always equals the total extra costs exactly (rounding rule RULE-03).
- Switching allocation to "by quantity" recalculates at once: A gets 133,333, B gets 66,667.
- A supplier can be chosen from the list, or created inline by the Owner (Should).
- Warehouse can start the lot with supplier, products and quantities. Purchase prices and extra costs are entered by the Owner, and Warehouse never sees them.

#### US-10 Check received goods by scanning (Kiểm nhận hàng bằng quét mã)
As a **Warehouse staff member**, I want to scan items when a lot arrives, so that quantities are checked before stock goes up.
- Each line shows expected and scanned quantities; differences are highlighted.
- Scanning an item that is not in the lot warns "Not in this lot" and is not counted.
- The Owner sees the differences before posting and can change line quantities to what really arrived.

#### US-11 Post a lot into stock (Ghi sổ lô vào kho)
As an **Owner**, I want to post a lot, so that stock rises with the right unit cost.
- On hand rises by each line quantity; one cost layer per line is created at its unit landed cost.
- A lot with a line that has no purchase price cannot be posted.
- The lot becomes read-only; history shows "Lot <number>" as the source.
- Posting twice (double click, two tabs) posts once; the second request is rejected without changes.
- A lot with no lines, a quantity ≤ 0 or a negative price cannot be posted.

#### US-12 Attach documents and late costs (Đính kèm chứng từ và chi phí về muộn)
As an **Owner**, I want to attach the invoice to a lot and add a cost that arrives after posting, so that the records and cost stay complete.
- PDF or image up to 5 MB can be attached and downloaded later.
- A late cost re-values the units still in stock; the share for units already sold is booked as a COGS adjustment with the date of the late cost.

### Epic D – Sales orders (Đơn bán)

#### US-13 Create a draft order quickly (Tạo đơn nháp nhanh)
As a **Sales staff member**, I want to create a draft order quickly, so that I can quote the customer while chatting.
- Adding a product fills the unit price from the product; I can change the price and add discounts.
- Totals update after every change.
- A draft does not change any stock number.
- The order list filters by status, channel and date and finds an order by its number, external order ID or customer.

#### US-14 Confirm only when stock is enough (Chỉ xác nhận khi đủ hàng)
As a **Sales staff member**, I want an order to be confirmed only when all items are available, so that we never sell what we don't have.
- Given enough stock, when I confirm, then every line is reserved and available drops by the line quantity.
- Given one short line, when I confirm, then nothing is reserved and the message lists each short line with the available quantity.
- Given 1 unit left and two people confirming orders for it at the same moment, exactly one succeeds.

#### US-15 Pick an order by scanning (Soạn đơn bằng quét mã)
As a **Warehouse staff member**, I want to pick an order by scanning each item, so that I never pack the wrong product.
- The pick list shows Confirmed orders, oldest first.
- A wrong product or one scan too many gives a warning sound and is not counted.
- Ship becomes possible when every line is fully scanned.

#### US-16 Ship an order (Xuất kho đơn hàng)
As a **Warehouse staff member**, I want to mark an order shipped, so that stock and cost of goods are recorded at the moment goods leave.
- On hand and reserved both drop by the line quantity.
- COGS per line follows FIFO: with layers 5 @ 110,000 then 10 @ 120,000, shipping 7 records COGS 790,000.
- Shipping twice does not deduct twice.
- A shipped order can later be marked Completed with no stock effect (Should).

#### US-17 Cancel an order (Hủy đơn)
As a **Sales staff member**, I want to cancel a draft or confirmed order with a reason, so that reserved stock is free again.
- Cancelling a Confirmed order returns the reserved units to available.
- A Shipped or Completed order has no Cancel action, and the API rejects it with "Use a return".

#### US-18 See profit per order (Xem lãi từng đơn)
As an **Owner**, I want to see the profit of each order, so that I know which orders and channels make money.
- The order shows revenue, discounts, COGS, marketplace fees, refunds, profit and margin, calculated by RULE-15.
- For Warehouse and Sales users these fields are absent from the API response, not just hidden on screen.

### Epic E – Marketplace import (Nhập đơn từ sàn)

#### US-19 Upload and preview a marketplace file (Tải lên và xem trước file đơn sàn)
As a **Sales staff member**, I want to upload the marketplace order file and see what will happen, so that I don't retype orders and nothing surprises me.
- Preview shows counts and rows for New, Status change, Unchanged, Needs review and Error; nothing is written before I press Apply.
- A file with wrong columns is rejected as a whole with the list of problems.
- Marketplace fees from the file are stored on each order.
- The summary after Apply can be downloaded as CSV.

#### US-20 Re-import without duplicates (Nhập lại không bị trùng)
As a **Sales staff member**, I want to upload every day's file without fear, so that the same order is never entered twice.
- Uploading the same file twice: the second preview shows every order as Unchanged.
- An order that moved from TO_SHIP to SHIPPED in a newer file is shipped (FIFO COGS recorded).
- A status that would move an order backwards (e.g. CANCELLED after we shipped) is not applied and is marked Needs review.

#### US-21 Map marketplace SKUs once (Ghép mã sàn một lần)
As a **Sales staff member**, I want to link each marketplace SKU to our product once, so that future files match automatically.
- An order with an unmapped SKU is listed as an Error and not imported.
- After I map the SKU and upload the same file again, that order is imported.

### Epic F – Returns (Trả hàng)

#### US-22 Create a return (Tạo phiếu trả hàng)
As a **Sales staff member**, I want to create a return for items a customer sends back, so that the warehouse knows what to expect.
- Only Shipped or Completed orders can have returns.
- Returned quantity per line cannot exceed shipped minus already returned.
- I can record the refund amount (Should), and it lowers the order profit.

#### US-23 Inspect returned items (Kiểm tra hàng trả)
As a **Warehouse staff member**, I want returned items to wait in a hold area until I inspect them, so that broken items are never resold.
- Received units appear in the Return hold warehouse and are not available.
- Restock moves units to the sellable warehouse with a new cost layer at the original unit COGS.
- Write off removes the units and records the loss.
- (Could) A return Received for more than 3 days without a full decision shows an alert.

### Epic G – Stock count (Kiểm kê)

#### US-24 Count stock with my phone (Kiểm kê bằng điện thoại)
As a **Warehouse staff member**, I want to count by scanning items on the shelf, so that a count takes minutes, not a day.
- Every scan adds 1 with a beep or vibration; I can also type a quantity for boxes.
- Two phones counting the same session add up.
- Scanning a product outside the session's selection warns me.

#### US-25 Review and approve a count (Duyệt kết quả kiểm kê)
As an **Owner**, I want to see the differences and their value before accepting a count, so that I fix stock knowingly.
- The variance list shows system quantity, counted quantity, difference and value.
- Products that moved during the count are flagged and must be recounted or confirmed first.
- Approve posts one adjustment per difference; Reject sends the session back to counting.

### Epic H – Reports & control (Báo cáo & kiểm soát)

#### US-26 Sales and profit report (Báo cáo doanh thu và lãi)
As an **Owner**, I want revenue and profit by period and channel, so that I see how the business is doing without spreadsheets.
- Totals match the sum of the orders shipped in the period (checked by a test with known data).
- Sales users see quantities and revenue only.
- The report downloads as CSV.

#### US-27 Know what to reorder (Biết nên nhập thêm gì)
As an **Owner**, I want best sellers, slow movers and a reorder suggestion, so that I buy the right goods.
- Best sellers by units and by profit for a chosen period.
- Slow movers show days since last sale and stock value.
- (Could) Reorder suggestion follows FR-RPT-04; low stock raises an in-app alert.

#### US-28 Know the value of my stock (Biết giá trị hàng tồn)
As an **Owner**, I want the value of stock at FIFO cost, so that I know how much money sits on the shelves.
- Value per product and warehouse equals the sum of remaining cost layers.
- The grand total matches the sum of the value change of all movements (RULE-12; checked by a test).

#### US-29 See who changed what (Xem ai đã sửa gì)
As an **Owner**, I want a record of every change, so that I can trace mistakes.
- Every write action creates one audit entry with user, time, action and entity.
- Audit entries cannot be edited or deleted through the app or the API.
- I can filter by user, entity and date (Should).

### Epic I – Customers (Khách hàng)

#### US-30 Keep customers and their history (Lưu khách và lịch sử mua)
As a **Sales staff member**, I want to save customers and see what they bought before, so that I serve repeat customers better.
- Phone and email are each unique; a duplicate shows the existing customer.
- The customer page shows number of orders, total spent, last order and the order list.
- Only name, phone, email and a note are stored.

#### US-31 Email only customers who confirmed (Chỉ gửi email cho khách đã xác nhận)
As a **Customer**, I want to confirm by email before I receive news and to leave with one click, so that I only get emails I asked for.
- After the invite, the customer is Pending until the link is clicked; then Subscribed with time and source.
- A link older than 7 days shows "Link expired" and offers a new one.
- Every marketing email has an unsubscribe link that takes effect at once.
- If the email service is down, the email stays in the outbox and is retried; it is never lost.
