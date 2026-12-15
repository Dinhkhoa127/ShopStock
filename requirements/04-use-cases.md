# 04 – Use Cases (Ca sử dụng)

A use case describes, step by step, how an actor and the system work together to reach one goal, **including what happens when things go wrong**. User stories say *what* is wanted; use cases say *how the conversation goes*.

How to read each use case:

| Part | Tên (VI) | Meaning |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Who starts the use case |
| Preconditions | Điều kiện trước | What must be true before it starts |
| Trigger | Sự kiện kích hoạt | What makes it start |
| Main success scenario | Luồng chính | The normal path, numbered steps |
| Alternative flows | Luồng thay thế | Other valid paths; `3a` branches from step 3 |
| Exceptions | Ngoại lệ | Error paths and how the system reacts |
| Postconditions | Kết quả sau cùng | What is true after success |

## 1. Actors (Tác nhân)

| Actor | Tên (VI) | Description |
| --- | --- | --- |
| Owner | Chủ shop | Full rights; approves costs, adjustments and counts |
| Warehouse | Nhân viên kho | Receives, picks, ships, inspects returns, counts |
| Sales | Nhân viên bán hàng | Customers, orders, marketplace import, returns |
| Customer | Khách hàng | Confirms or cancels an email subscription |
| Email service | Dịch vụ email | External provider that delivers emails |
| System worker | Tiến trình nền | Background job that sends emails and raises alerts |

## 2. Use case list (Danh sách)

| ID | Use case | Tên (VI) | Primary actor | Priority |
| --- | --- | --- | --- | --- |
| UC-01 | Sign in | Đăng nhập | All staff | Must |
| UC-02 | Receive and post a purchase lot | Nhận và ghi sổ lô nhập | Warehouse, Owner | Must |
| UC-03 | Create and confirm a sales order | Tạo và xác nhận đơn bán | Sales | Must |
| UC-04 | Pick and ship an order | Soạn và xuất kho đơn hàng | Warehouse | Must |
| UC-05 | Cancel an order | Hủy đơn | Sales | Must |
| UC-06 | Import marketplace orders | Nhập đơn từ sàn | Sales | Must |
| UC-07 | Process a return | Xử lý trả hàng | Sales, Warehouse | Must |
| UC-08 | Count stock | Kiểm kê kho | Warehouse, Owner | Must |
| UC-09 | View sales and profit report | Xem báo cáo doanh thu và lãi | Owner | Must |
| UC-10 | Manage users and roles | Quản lý người dùng và vai trò | Owner | Must |
| UC-11 | Customer email opt-in | Khách đăng ký nhận tin | Sales, Customer | Could |

```mermaid
flowchart LR
    Owner([Owner<br/>Chủ shop])
    WH([Warehouse<br/>Nhân viên kho])
    Sales([Sales<br/>Nhân viên bán hàng])
    Cust([Customer<br/>Khách hàng])
    subgraph ShopStock
        UC01((UC-01 Sign in))
        UC02((UC-02 Post lot))
        UC03((UC-03 Confirm order))
        UC04((UC-04 Pick & ship))
        UC05((UC-05 Cancel order))
        UC06((UC-06 Import orders))
        UC07((UC-07 Return))
        UC08((UC-08 Count stock))
        UC09((UC-09 Profit report))
        UC10((UC-10 Users))
        UC11((UC-11 Email opt-in))
    end
    Owner --- UC01 & UC02 & UC08 & UC09 & UC10
    WH --- UC01 & UC02 & UC04 & UC07 & UC08
    Sales --- UC01 & UC03 & UC05 & UC06 & UC07 & UC11
    Cust --- UC11
```

## 3. Use case details (Chi tiết)

### UC-01 Sign in (Đăng nhập)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Any staff member |
| Goal | Mục tiêu | Use the functions allowed for their role |
| Preconditions | Điều kiện trước | The account exists and is active |
| Trigger | Sự kiện kích hoạt | User opens the web or mobile app without a valid session |
| Postconditions | Kết quả sau cùng | A session exists; the sign-in is in the audit log |
| Related | Liên quan | FR-AUTH-01, FR-AUTH-02, FR-AUTH-05, US-02 |

**Main success scenario (Luồng chính)**
1. User enters email and password.
2. System checks the credentials, that the account is active and not locked.
3. System issues an access token (15 minutes) and a refresh token (7 days).
4. System shows the home screen with only the menus the role allows.

**Alternative flows (Luồng thay thế)**
- 2a. First sign-in with a temporary password: system asks for a new password before step 3.
- 4a. Later, the access token expires during work: the app uses the refresh token silently; the system issues new tokens and revokes the old refresh token.

**Exceptions (Ngoại lệ)**
- 2b. Wrong email or password: "Email or password is incorrect" (never says which one); failure counter +1.
- 2c. Fifth failure within 15 minutes: account locked for 15 minutes; message says so.
- 2d. Correct password but account deactivated: "Account disabled, contact the owner".

---

### UC-02 Receive and post a purchase lot (Nhận và ghi sổ lô nhập)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Warehouse (goods and quantities), Owner (costs and posting) |
| Goal | Mục tiêu | Stock increases with the correct unit landed cost |
| Preconditions | Điều kiện trước | Supplier and products exist; the user is signed in |
| Trigger | Sự kiện kích hoạt | Goods and the supplier invoice arrive |
| Postconditions | Kết quả sau cùng | Cost layers and stock movements created; lot is read-only |
| Related | Liên quan | FR-PUR-01, FR-PUR-02, FR-PUR-03, FR-PUR-04, FR-PUR-05, FR-PUR-06, US-09, US-10, US-11 |

**Main success scenario (Luồng chính)**
1. Warehouse creates a lot: supplier, destination warehouse, invoice number and date.
2. Warehouse adds lines: product and quantity. The screen neither shows nor asks for prices.
3. Warehouse scans the arriving items on the phone; system counts scanned quantity per line.
4. Owner opens the lot and compares expected and scanned quantities.
5. Owner enters the unit purchase price of each line, adds extra costs and picks the allocation method (by value or by quantity).
6. System allocates the costs (RULE-03) and shows the allocated amount and unit landed cost per line.
7. Owner posts the lot.
8. System, in one transaction: creates one cost layer per line, increases on hand, writes one movement per line, writes the audit entry and locks the lot.

**Alternative flows (Luồng thay thế)**
- 1a. The Owner creates the lot and its lines, with the purchase prices at once.
- 3a. No receiving check (no phone at hand): continue at step 4 without scanned quantities.
- 4a. A scanned quantity differs: Owner changes the line quantity to what really arrived; continue at step 5.

**Exceptions (Ngoại lệ)**
- 3b. Scanned item is not in the lot: warning "Not in this lot"; not counted.
- 7a. Lot has no lines, a quantity ≤ 0, or a missing or negative price: posting rejected with every reason listed.
- 7b. Lot already posted (double click, second tab): second request rejected; nothing duplicated.
- 8a. Any database error: the whole transaction rolls back; the lot stays Draft.

---

### UC-03 Create and confirm a sales order (Tạo và xác nhận đơn bán)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Sales |
| Goal | Mục tiêu | The order is promised stock that really exists |
| Preconditions | Điều kiện trước | Products are Active; Sales signed in |
| Trigger | Sự kiện kích hoạt | A customer wants to buy |
| Postconditions | Kết quả sau cùng | Order Confirmed; reserved stock up, available stock down |
| Related | Liên quan | FR-ORD-01, FR-ORD-02, FR-ORD-03, US-13, US-14 |

**Main success scenario (Luồng chính)**
1. Sales creates a draft order: channel Manual, customer (optional), warehouse.
2. Sales adds lines by scanning or searching; system fills the unit price from the product.
3. Sales sets discounts; system recalculates totals.
4. Sales presses Confirm.
5. System locks the stock rows of the order's products and checks available stock for every line (RULE-01).
6. System reserves every line, sets the order to Confirmed, writes movements and the audit entry, all in one transaction.
7. System shows the order as Confirmed.

**Alternative flows (Luồng thay thế)**
- 1a. New customer: Sales creates the customer inside the order screen (FR-CUS-01), then continues.
- 4a. Sales saves the draft and confirms it later.

**Exceptions (Ngoại lệ)**
- 5a. One or more lines short: nothing is reserved; message lists each short line with requested and available quantity (RULE-05).
- 5b. Two users confirm orders for the last units at the same moment: the row lock makes one wait; exactly one succeeds, the other gets 5a.
- 5c. A product was set Inactive after the draft was made: that line is rejected with a message.

---

### UC-04 Pick and ship an order (Soạn và xuất kho đơn hàng)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Warehouse |
| Goal | Mục tiêu | Goods leave with stock and cost of goods recorded |
| Preconditions | Điều kiện trước | Order is Confirmed |
| Trigger | Sự kiện kích hoạt | Order is ready to pack |
| Postconditions | Kết quả sau cùng | Order Shipped; on hand and reserved down; COGS stored per line |
| Related | Liên quan | FR-ORD-04, FR-ORD-05, FR-ORD-07, US-15, US-16 |

**Main success scenario (Luồng chính)**
1. Warehouse opens the pick list on the phone (Confirmed orders, oldest first).
2. Warehouse selects an order; system shows lines and quantities.
3. Warehouse scans each item; system ticks the quantities.
4. When every line is complete, Warehouse presses Ship.
5. System, in one transaction: lowers on hand and reserved, takes units from cost layers FIFO (RULE-04), stores COGS per line, writes movements and the audit entry, sets Shipped.
6. System shows the order as Shipped.

**Alternative flows (Luồng thay thế)**
- 1a. Working on the web without a phone: Warehouse ticks lines by hand, then step 4.
- 6a. Later the parcel is delivered: Warehouse or Sales marks the order Completed (no stock effect).

**Exceptions (Ngoại lệ)**
- 3a. Wrong product scanned: warning sound, not counted.
- 3b. More units scanned than ordered: warning, extra not counted.
- 5a. The order was cancelled meanwhile: rejected; system shows the current status.
- 5b. Ship pressed twice: the second request changes nothing and returns the current state.
- 5c. Cost layers do not cover the quantity (data error): transaction rolls back, error logged, Owner alerted.

---

### UC-05 Cancel an order (Hủy đơn)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Sales |
| Goal | Mục tiêu | Free the stock of an order that will not ship |
| Preconditions | Điều kiện trước | Order is Draft or Confirmed |
| Trigger | Sự kiện kích hoạt | Customer cancels, or Sales made a mistake |
| Postconditions | Kết quả sau cùng | Order Cancelled; reservations released |
| Related | Liên quan | FR-ORD-06, US-17 |

**Main success scenario (Luồng chính)**
1. Sales opens the order and presses Cancel.
2. System asks for a reason.
3. Sales enters the reason and confirms.
4. System, in one transaction: releases reservations if the order was Confirmed, sets Cancelled, writes movements and the audit entry.

**Exceptions (Ngoại lệ)**
- 1a. Order is Shipped or Completed: Cancel is not shown; a direct API call is rejected with "Use a return" (RULE-06).

---

### UC-06 Import marketplace orders (Nhập đơn từ sàn)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Sales |
| Goal | Mục tiêu | Marketplace orders are in the system once, with the right status and fees |
| Preconditions | Điều kiện trước | Sales signed in; marketplace file downloaded |
| Trigger | Sự kiện kích hoạt | Daily routine, or new orders on the marketplace |
| Postconditions | Kết quả sau cùng | Orders mirror the file; re-applying the same file changes nothing |
| Related | Liên quan | FR-IMP-01, FR-IMP-02, FR-IMP-03, FR-IMP-04, FR-IMP-05, FR-IMP-06, US-19, US-20, US-21 |

**Main success scenario (Luồng chính)**
1. Sales uploads the file and chooses the channel.
2. System checks the format: required columns, data types, size ≤ 5 MB.
3. System groups rows by external order ID and compares each order with the system (key: channel + external order ID).
4. System shows the preview: New, Status change, Unchanged, Needs review, Error, with counts.
5. Sales presses Apply.
6. System applies each order in its own transaction: new orders created with their mapped status and stock effect (RULE-08); forward status changes applied; fees stored.
7. System shows the summary and offers it as a CSV download.

**Alternative flows (Luồng thay thế)**
- 4a. Some orders have unmapped SKUs (Error): Sales maps them (US-21) and uploads the same file again; those orders now show as New.
- 5a. Sales cancels at the preview: nothing changes.

**Exceptions (Ngoại lệ)**
- 2a. Wrong format: the whole file is rejected with a list of problems; nothing is written.
- 6a. A new TO_SHIP order lacks stock: it is created as Draft and marked Needs review.
- 6b. A backward or conflicting change (e.g. CANCELLED for an order already Shipped): not applied; marked Needs review.
- 6c. One order fails with a database error: only that order rolls back; the others are applied; the summary shows the failure.

---

### UC-07 Process a return (Xử lý trả hàng)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Sales (create), Warehouse (receive, QC) |
| Goal | Mục tiêu | Every returned unit is inspected, then restocked or written off |
| Preconditions | Điều kiện trước | Order is Shipped or Completed |
| Trigger | Sự kiện kích hoạt | Customer asks to return items |
| Postconditions | Kết quả sau cùng | Return Closed; stock, cost and loss recorded |
| Related | Liên quan | FR-RET-01, FR-RET-02, FR-RET-03, FR-RET-04, FR-RET-05, US-22, US-23 |

**Main success scenario (Luồng chính)**
1. Sales creates a return: order, lines, quantities, reason.
2. System checks quantity ≤ shipped − already returned; return is Requested.
3. Parcel arrives; Warehouse marks the return Received; system puts the units into the Return hold warehouse.
4. Warehouse inspects each line and chooses Restock or Write off, with a note.
5. System, in one transaction per decision: Restock moves units to the order's sellable warehouse with a new cost layer at the original unit COGS; Write off removes the units and records the loss (RULE-10).
6. Sales records the refund amount.
7. When every line has a decision, the return is Closed.

**Alternative flows (Luồng thay thế)**
- 4a. Only some lines inspected today: the return stays Received; the rest is decided later.
- 6a. No refund (e.g. exchange): Sales leaves the refund at 0.

**Exceptions (Ngoại lệ)**
- 2a. Quantity too high: rejected with the maximum allowed.
- 3a. Parcel never arrives: Sales cancels the return (only while Requested).

---

### UC-08 Count stock (Kiểm kê kho)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Warehouse (count), Owner (approve) |
| Goal | Mục tiêu | System stock matches the shelf |
| Preconditions | Điều kiện trước | No other open session for the same warehouse |
| Trigger | Sự kiện kích hoạt | Scheduled count or a suspected error |
| Postconditions | Kết quả sau cùng | Adjustments posted; session Approved |
| Related | Liên quan | FR-CNT-01, FR-CNT-02, FR-CNT-03, FR-CNT-04, FR-WH-04, US-24, US-25 |

**Main success scenario (Luồng chính)**
1. Warehouse starts a session for a warehouse (all products or a selection).
2. System records the start time and the system quantity per product.
3. Staff scan items on their phones; each scan adds 1; a quantity can be typed for boxes.
4. Warehouse submits the session.
5. System builds the variance list: counted − system quantity, and the value RULE-11 would post right now (upward: last landed unit cost; downward: FIFO layers as they stand). Products that moved after step 2 are flagged (RULE-16).
6. Owner resolves flagged products (recount or confirm) and approves.
7. System posts one adjustment per variance line (RULE-11) in one transaction; session Approved.

**Alternative flows (Luồng thay thế)**
- 3a. Several phones count the same session: their counts add up per product.
- 3b. A product outside the selection is scanned: warning; Owner may add it to the session.

**Exceptions (Ngoại lệ)**
- 1a. A session for that warehouse is already open: rejected with a link to it.
- 6a. Owner rejects: session back to Counting.
- 7a. Upward adjustment for a product never purchased: Owner must enter a unit cost before approval.

---

### UC-09 View sales and profit report (Xem báo cáo doanh thu và lãi)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Owner |
| Goal | Mục tiêu | Know revenue and profit for a period |
| Preconditions | Điều kiện trước | Owner signed in |
| Trigger | Sự kiện kích hoạt | Weekly or monthly review |
| Postconditions | Kết quả sau cùng | None (read-only) |
| Related | Liên quan | FR-RPT-01, FR-RPT-02, FR-RPT-06, FR-ORD-09, US-18, US-26 |

**Main success scenario (Luồng chính)**
1. Owner opens Reports and picks a period and channel.
2. System calculates revenue, discounts, COGS, fees, refunds, profit and margin from orders shipped and returns closed in the period (RULE-15).
3. System shows totals, a breakdown by channel and by day/week/month, and top products.
4. Owner opens one order from the list to see its profit detail.
5. Owner downloads the report as CSV.

**Alternative flows (Luồng thay thế)**
- 1a. A Sales user opens Reports: sees quantities and revenue only; cost and profit are not in the API response.

**Exceptions (Ngoại lệ)**
- 2a. Period longer than 366 days: rejected with "Pick a shorter period".

---

### UC-10 Manage users and roles (Quản lý người dùng và vai trò)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Owner |
| Goal | Mục tiêu | Each staff member has exactly the access their job needs |
| Preconditions | Điều kiện trước | Owner signed in |
| Trigger | Sự kiện kích hoạt | Someone joins, changes job or leaves |
| Postconditions | Kết quả sau cùng | Account created, changed or deactivated; audit entry written |
| Related | Liên quan | FR-AUTH-03, FR-AUTH-04, US-01 |

**Main success scenario (Luồng chính)**
1. Owner opens Users and adds a user: name, email, role, temporary password.
2. System creates the account, flagged "must change password".
3. Owner hands the temporary password to the person outside the system.

**Alternative flows (Luồng thay thế)**
- 1a. Change role: Owner picks a new role; it applies at the user's next token refresh (≤ 15 minutes).
- 1b. Deactivate: system revokes the user's refresh tokens at once.

**Exceptions (Ngoại lệ)**
- 2a. Email already used: rejected.
- 1c. Deactivating or demoting the last active Owner: rejected.

---

### UC-11 Customer email opt-in (Khách đăng ký nhận tin)

| Field | Trường (VI) | Detail |
| --- | --- | --- |
| Primary actor | Tác nhân chính | Sales (invite), Customer (confirm) |
| Supporting actor | Tác nhân phụ | System worker, Email service |
| Goal | Mục tiêu | Only customers who confirmed receive marketing email |
| Preconditions | Điều kiện trước | Customer has an email; customer agreed to receive an invite |
| Trigger | Sự kiện kích hoạt | Sales presses "Invite to newsletter" |
| Postconditions | Kết quả sau cùng | Customer Subscribed with time and source |
| Related | Liên quan | FR-CUS-03, FR-CUS-04, FR-CUS-05, US-31 |

**Main success scenario (Luồng chính)**
1. Sales opens the customer and presses "Invite to newsletter".
2. System sets the customer Pending and writes a confirmation email to the outbox, in one transaction.
3. System worker picks up the email and sends it through the email service.
4. Customer clicks the confirmation link within 7 days.
5. System marks the customer Subscribed with time and source.

**Alternative flows (Luồng thay thế)**
- 4a. Link expired: the page says so and offers to send a new one (back to step 2).
- 5a. Later the customer clicks Unsubscribe in any marketing email: system marks Unsubscribed at once.

**Exceptions (Ngoại lệ)**
- 3a. Email service down: worker retries with growing delay, up to 5 times; then marks the email Failed for the Owner to see. The email is never lost.
- 4b. Link clicked twice: the second click shows "Already confirmed"; nothing changes.
