# ADR-0007 Sign-in with Identity, JWT and rotated refresh tokens (Đăng nhập bằng Identity, JWT và refresh token xoay vòng)

Status: Accepted, 15/12/2026

## Problem (Vấn đề)

One API serves a web app and later a phone app (FR-AUTH-01). People should stay signed in while they work, but a stolen token must not be useful for long, and a deactivated account must lose access quickly (US-01, NFR-SEC-02). Every endpoint must be closed unless someone decides otherwise (NFR-SEC-03).

## Decision (Quyết định)

**Two tokens.**

| Token | Tên (VI) | Life | Form | Can it be revoked? |
| --- | --- | --- | --- | --- |
| Access token | Token truy cập | 15 minutes | JWT signed with HMAC-SHA256; holds user ID, name and role | No. It is checked without the database and simply expires |
| Refresh token | Token làm mới | 7 days, counted again at every refresh | 256 random bits; the database stores only its SHA-256 | Yes, it is a row in `refresh_tokens` |

**The refresh token works once.** Each refresh revokes it and issues a new one in the same *family* (one family = one sign-in). If an already used token comes back, someone may hold a copy, and the server cannot tell who is the real user. It revokes the whole family, so both have to sign in again.

- The token's row is locked with `SELECT … FOR UPDATE` while it is exchanged. Without the lock, two requests at the same moment would both get a new token.
- Two browser tabs can send the same token by accident. Within 10 seconds the second one is refused with `auth.refresh_token_already_used` but the family is kept. The client tries again with the new token.

**How it travels.** On the web: a cookie with `HttpOnly`, `Secure`, `SameSite=Strict` and `Path=/api/auth`, so scripts cannot read it and other websites cannot make the browser send it. On mobile: in the response body, to be kept in the phone's keychain. The access token is always in the body.

**Identity for accounts, without its roles, cookies or pages.** `UserManager<User>` does the password hashing, the unique email check and the concurrency check. A user has exactly one role (FR-AUTH-03), so it is a column on `users` and not Identity's many-to-many role tables.

**One exception to ADR-0005.** Services normally reach data only through `IUnitOfWork`. `AuthService` also uses `UserManager`, which plays the part of the user repository. Both share the DbContext of the request, so `ExecuteInTransactionAsync` covers them together.

**Deny by default.** A fallback policy requires sign-in on every endpoint. `[AllowAnonymous]` is written only on sign-in, refresh and `/health`. Each business endpoint names a permission from the matrix (requirements/02 §15), and `Permissions.cs` is the only place that knows which roles have it. Tests read the endpoint list from the running API, so a new endpoint that is left open, or names no permission, fails the build.

**Temporary passwords.** With a temporary password, sign-in answers `auth.password_change_required` and issues no token. The client sends the same request again with `newPassword`. This keeps the list of open endpoints short and needs no "half signed in" state.

## Alternatives (Các cách khác)

| Option | Cách khác (VI) | Why not |
| --- | --- | --- |
| Server session with a cookie | Phiên lưu ở server | Simpler for a web app alone, but the phone app needs tokens, and that would mean two systems. |
| One long-lived JWT | Một JWT sống lâu | No refresh logic, but a stolen token or a dismissed employee keeps access for days. |
| Refresh token in `localStorage` | Lưu trong `localStorage` | Easier to code. Any script injected into the page could read it. |
| Identity's built-in API endpoints (`MapIdentityApi`) | API có sẵn của Identity | Ready-made, but includes open self-registration, and its refresh tokens cannot be revoked one by one. |
| Keycloak, Auth0 or similar | Dịch vụ đăng nhập ngoài | Right for many apps or single sign-on. Here it would be one more system to run for a handful of users. |

## Consequences (Hệ quả)

- A new role or a deactivation reaches a signed-in user within 15 minutes, not at once. That is accepted in UC-10. Checking the database on every call would remove the delay and also the main benefit of a JWT.
- `SameSite=Strict` means the web app and the API must be served from the same site when deployed, for example with `/api` proxied by the web host.
- Changing `Jwt:SigningKey` invalidates every access token. Users do not notice: the next refresh gives them a new one.
- Old rows stay in `refresh_tokens`. They need a clean-up job once there are background jobs (R2).
- Not built yet: account lock after failed sign-ins (FR-AUTH-05) and the sign-in rate limit (NFR-SEC-08). Both should be in place before the API is public.
