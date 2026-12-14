# 05 – Non-functional Requirements (Yêu cầu phi chức năng)

Non-functional requirements say **how well** the system must work. Each has a measure, so it can be tested instead of argued about.

## 1. Security (Bảo mật)

| ID | Requirement | Tên (VI) | Measure / how we verify | Priority |
| --- | --- | --- | --- | --- |
| NFR-SEC-01 | Passwords are hashed | Mật khẩu được băm | ASP.NET Core Identity hasher; no password in plain text in the database, logs or responses. Review + test. | Must |
| NFR-SEC-02 | Short-lived tokens | Token sống ngắn | Access token 15 minutes; refresh token 7 days, rotated on every use, stored hashed, revocable. Web keeps the refresh token in an httpOnly, Secure, SameSite cookie; mobile in the iPhone keychain (`expo-secure-store`). | Must |
| NFR-SEC-03 | Deny by default | Mặc định là chặn | Every endpoint requires sign-in except sign-in, token refresh, health and the opt-in link. Integration test calls every endpoint without a token and expects 401. | Must |
| NFR-SEC-04 | Server-side authorization | Phân quyền ở server | Each endpoint declares a permission policy from the matrix in FR §15. Tests call Owner-only endpoints as Sales and Warehouse and expect 403. | Must |
| NFR-SEC-05 | Cost data never leaks | Không lộ giá vốn | Cost, COGS, profit and stock value fields are absent from responses for roles without that permission (separate response models, not hidden fields). Tested. | Must |
| NFR-SEC-06 | Input validation | Kiểm tra dữ liệu vào | Every request body is validated (types, ranges, lengths); queries use EF Core parameters only, never string-built SQL. | Must |
| NFR-SEC-07 | Safe file handling | Xử lý file an toàn | Uploads ≤ 5 MB, allowed types only, parsed on the server, never executed or served back as-is. CSV exports escape cells starting with `=`, `+`, `-`, `@` (CSV injection). | Must |
| NFR-SEC-08 | Sign-in rate limit | Giới hạn tần suất đăng nhập | Max 10 sign-in attempts per minute per IP (ASP.NET Core rate limiter) plus account lock (FR-AUTH-05). | Should |
| NFR-SEC-09 | HTTPS and security headers | HTTPS và header bảo mật | HTTPS only with HSTS; `Content-Security-Policy`, `X-Content-Type-Options: nosniff`, `frame-ancestors 'none'`; CORS allows only the web app's origin. | Should |
| NFR-SEC-10 | Secrets out of git | Không đưa bí mật lên git | Connection strings and keys come from user-secrets (dev) and environment variables (deploy). A secret scanner runs in CI. | Must |
| NFR-SEC-11 | Vulnerable packages checked | Kiểm thư viện có lỗ hổng | CI runs `dotnet list package --vulnerable` and `npm audit`; high/critical issues fail the build or are written down with a reason. | Should |
| NFR-SEC-12 | No sensitive data in logs | Không ghi dữ liệu nhạy cảm vào log | Logs never contain passwords, tokens, full emails or phone numbers. | Must |

## 2. Reliability and data integrity (Độ tin cậy và toàn vẹn dữ liệu)

| ID | Requirement | Tên (VI) | Measure / how we verify | Priority |
| --- | --- | --- | --- | --- |
| NFR-REL-01 | One transaction per stock operation | Mỗi thao tác kho là một giao dịch | Confirm, ship, cancel, post, return decision and adjustment change all their rows or none. Test forces a failure mid-way and checks nothing changed. | Must |
| NFR-REL-02 | No negative stock under concurrency | Không âm kho khi nhiều người thao tác | 20 parallel confirm requests for 10 available units: exactly 10 units reserved, never more. Automated test against real PostgreSQL. | Must |
| NFR-REL-03 | Repeated requests apply once | Gửi lại không áp dụng hai lần | Double click or network retry on post, confirm, ship, apply import does not apply twice (status checks + unique keys). Tested. | Must |
| NFR-REL-04 | Ledger and audit are append-only | Sổ kho và nhật ký chỉ thêm | No update/delete code path exists for movements and audit entries; the database user of the app has no `DELETE` on those tables (Could). | Must |
| NFR-REL-05 | Stock always reconciles | Tồn luôn khớp sổ | A check (test + admin endpoint) confirms on hand = Σ on-hand changes, reserved = Σ reserved changes, and stock value = Σ remaining cost layers = Σ value changes in the ledger. | Should |
| NFR-REL-06 | Backups | Sao lưu | Deployed database is backed up daily; a restore is tried once before the demo. | Could |

## 3. Performance (Hiệu năng)

| ID | Requirement | Tên (VI) | Measure / how we verify | Priority |
| --- | --- | --- | --- | --- |
| NFR-PERF-01 | Paged lists | Danh sách phân trang | Default 50, max 200 rows per page; no endpoint returns an unbounded list. | Must |
| NFR-PERF-02 | Fast lists | Danh sách nhanh | With seed data of 5,000 products and 50,000 orders, list and search endpoints answer in < 500 ms (p95) on a dev laptop. | Should |
| NFR-PERF-03 | Fast scan lookup | Tra mã nhanh | Barcode lookup answers in < 300 ms (p95). | Must |
| NFR-PERF-04 | Import speed | Tốc độ nhập file | A 5,000-row marketplace file is previewed in < 30 s. | Should |

## 4. Data (Dữ liệu)

| ID | Requirement | Tên (VI) | Measure / how we verify | Priority |
| --- | --- | --- | --- | --- |
| NFR-DATA-01 | Time in UTC | Lưu giờ theo UTC | Timestamps stored in UTC; shown in Asia/Ho_Chi_Minh. | Must |
| NFR-DATA-02 | Money precision | Độ chính xác tiền | Follows RULE-14; money never stored as floating point. | Must |
| NFR-DATA-03 | Schema through migrations | Đổi CSDL qua migration | Every schema change is an EF Core migration in git; the database can be rebuilt from zero with one command. | Must |
| NFR-DATA-04 | Minimal personal data | Dữ liệu cá nhân tối thiểu | Customers: name, phone, email, note only. No address, ID number or birthday. | Must |
| NFR-DATA-05 | Fictional seed data | Dữ liệu mẫu giả | A seed script creates realistic but fictional products, lots and orders for demos and performance tests. | Must |

## 5. Usability (Dễ sử dụng)

| ID | Requirement | Tên (VI) | Measure / how we verify | Priority |
| --- | --- | --- | --- | --- |
| NFR-USE-01 | Vietnamese UI | Giao diện tiếng Việt | All screens and messages in Vietnamese; code, API and database names in English (D-07). | Must |
| NFR-USE-02 | Web on desktop and tablet | Web chạy trên máy tính và tablet | Usable from 1024 px wide; tables scroll instead of breaking the layout. | Should |
| NFR-USE-03 | Mobile on iPhone | App chạy trên iPhone | Runs through Expo Go on a recent iOS; scanning supports EAN-13, Code 128 and QR; every scan gives sound or vibration feedback. | Must |
| NFR-USE-04 | Clear errors | Thông báo lỗi rõ ràng | Errors say what went wrong and what to do; API errors use one JSON shape (RFC 9457 problem details) with a stable code. | Must |

## 6. Maintainability and operations (Bảo trì và vận hành)

| ID | Requirement | Tên (VI) | Measure / how we verify | Priority |
| --- | --- | --- | --- | --- |
| NFR-MNT-01 | Tested domain rules | Quy tắc nghiệp vụ có test | Unit tests for allocation, FIFO, status moves, import mapping, profit; integration tests against a real PostgreSQL test database, rebuilt on every run (ADR-0006). | Must |
| NFR-MNT-02 | CI on every push | CI cho mỗi lần push | GitHub Actions builds and tests backend and web, and lints the web code. | Must |
| NFR-MNT-03 | API documented | Tài liệu API | OpenAPI document generated from the code and viewable in the browser in development. | Must |
| NFR-MNT-04 | One-command local start | Chạy local bằng một lệnh | With PostgreSQL installed and the connection string set once, `dotnet run` starts the API and creates, migrates and seeds the database by itself. The README lists the one-time steps. | Must |
| NFR-MNT-05 | Structured logs | Log có cấu trúc | JSON logs with a request ID that is also returned in error responses. | Should |
| NFR-MNT-06 | Health check | Kiểm tra sống | `/health` reports API and database status. | Should |
