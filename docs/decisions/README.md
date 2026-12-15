# Architecture decisions (Quyết định kiến trúc)

One short record per decision that someone could reasonably have made differently. Each record says what the problem was, what was chosen, what else was considered and what it costs. A decision that changes later gets a new record that replaces the old one; the old one is kept and marked *Superseded*.

| ID | Decision | Quyết định (VI) | Status |
| --- | --- | --- | --- |
| [0001](0001-stock-concurrency.md) | Lock stock rows on confirm, plus a database check | Khóa dòng tồn khi xác nhận đơn, thêm ràng buộc CSDL | Accepted |
| [0002](0002-fifo-cost-layers.md) | FIFO through cost layers that track their remaining value | FIFO bằng lớp giá vốn có theo dõi giá trị còn lại | Accepted |
| [0003](0003-money-ids-and-statuses.md) | Money as `numeric`, `bigint` keys, statuses as checked text | Tiền kiểu `numeric`, khóa `bigint`, trạng thái là text có kiểm tra | Accepted |
| [0004](0004-layered-backend.md) | Four-project layered backend without MediatR or AutoMapper | Backend 4 tầng, không dùng MediatR, AutoMapper | Superseded by 0005 |
| [0005](0005-n-layer-with-repositories.md) | N-layer: Controller → Service → Repository, with Unit of Work | Kiến trúc N-layer có Unit of Work, Generic Repository | Accepted |
| [0006](0006-local-postgresql-without-docker.md) | Local PostgreSQL instead of Docker | Dùng PostgreSQL cài trên máy thay cho Docker | Accepted |
| [0007](0007-sign-in-with-identity-and-jwt.md) | Sign-in with Identity, JWT and rotated refresh tokens | Đăng nhập bằng Identity, JWT và refresh token xoay vòng | Accepted |
