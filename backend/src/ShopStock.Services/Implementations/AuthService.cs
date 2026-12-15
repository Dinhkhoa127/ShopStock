using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Repositories.Interfaces;
using ShopStock.Services.DTOs.Auth;
using ShopStock.Services.Exceptions;
using ShopStock.Services.Interfaces;
using ShopStock.Services.Security;

namespace ShopStock.Services.Implementations;

/// <summary>
/// Sign-in, session refresh and sign-out (UC-01, ADR-0007). Users are read and written through Identity's
/// <see cref="UserManager{TUser}"/>, which shares this request's DbContext with the unit of work.
/// </summary>
public sealed partial class AuthService(
    UserManager<User> users,
    IUnitOfWork unitOfWork,
    IAccessTokenIssuer accessTokens,
    TimeProvider clock,
    ILogger<AuthService> logger) : IAuthService
{
    // Checked when the email is unknown, see LoginAsync. Its password is random and thrown away.
    private static readonly User NoUser = new();
    private static readonly string NoUserPasswordHash =
        new PasswordHasher<User>().HashPassword(NoUser, RefreshTokenSecret.Generate());

    public async Task<Session> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var client = request.Client ?? throw new ArgumentException("Client is required.", nameof(request));

        var user = await users.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            // Spend the same time as for a real account, or the response time would tell which emails exist.
            users.PasswordHasher.VerifyHashedPassword(NoUser, NoUserPasswordHash, request.Password);
            throw InvalidCredentials();
        }

        if (!await users.CheckPasswordAsync(user, request.Password))
        {
            throw InvalidCredentials();
        }

        // From here on the caller has proved who they are, so a precise answer gives nothing away.
        if (!user.IsActive)
        {
            throw new ForbiddenException("auth.account_disabled", "Tài khoản đã bị khóa, vui lòng liên hệ chủ cửa hàng.");
        }

        CheckNewPassword(user, request);

        return await unitOfWork.ExecuteInTransactionAsync(
            async transactionToken =>
            {
                if (user.MustChangePassword)
                {
                    await ReplaceTemporaryPasswordAsync(user, request.Password, request.NewPassword!, transactionToken);
                }

                var (session, _) = await StartSessionAsync(user, Guid.NewGuid(), client, transactionToken);
                return session;
            },
            cancellationToken);
    }

    public async Task<Session> RefreshAsync(string? refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            throw SessionExpired();
        }

        // A refusal is returned, not thrown, from inside the transaction: throwing would roll back
        // the revocation that a stolen token must cause.
        var (session, refusal) = await unitOfWork.ExecuteInTransactionAsync(
            transactionToken => RotateAsync(RefreshTokenSecret.Hash(refreshToken), transactionToken),
            cancellationToken);

        return session ?? throw refusal ?? SessionExpired();
    }

    public async Task LogoutAsync(long userId, string? refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            return;
        }

        await unitOfWork.ExecuteInTransactionAsync(
            async transactionToken =>
            {
                // The row lock makes this wait for a refresh in progress, so the token it creates is revoked too.
                var token = await unitOfWork.RefreshTokens.FindByHashForUpdateAsync(
                    RefreshTokenSecret.Hash(refreshToken), transactionToken);
                if (token is null || token.UserId != userId)
                {
                    return false;
                }

                await unitOfWork.RefreshTokens.RevokeFamilyAsync(
                    token.FamilyId, RefreshTokenRevokedReason.SignedOut, UtcNow(), transactionToken);
                return true;
            },
            cancellationToken);
    }

    private async Task<(Session? Session, AppException? Refusal)> RotateAsync(
        string tokenHash, CancellationToken cancellationToken)
    {
        var current = await unitOfWork.RefreshTokens.FindByHashForUpdateAsync(tokenHash, cancellationToken);
        if (current is null)
        {
            return (null, SessionExpired());
        }

        var now = UtcNow(); // read after the lock, because waiting for it can take a while
        if (current.RevokedAt is { } revokedAt)
        {
            if (current.RevokedReason != RefreshTokenRevokedReason.Rotated)
            {
                return (null, SessionExpired());
            }

            if (now - revokedAt <= SessionLifetimes.ReuseGrace)
            {
                return (null, new UnauthenticatedException(
                    "auth.refresh_token_already_used", "Phiên vừa được làm mới ở nơi khác, vui lòng thử lại."));
            }

            // Either a thief or the real user holds an old copy, and we cannot tell which. End the session for both.
            await unitOfWork.RefreshTokens.RevokeFamilyAsync(
                current.FamilyId, RefreshTokenRevokedReason.ReuseDetected, now, cancellationToken);
            LogTokenReuse(current.UserId, current.FamilyId);
            return (null, SessionExpired());
        }

        if (current.ExpiresAt <= now)
        {
            return (null, SessionExpired());
        }

        // Read again on every refresh, so a new role or a deactivation applies within 15 minutes (UC-10).
        var user = await users.FindByIdAsync(current.UserId.ToString(CultureInfo.InvariantCulture));
        if (user is not { IsActive: true })
        {
            await unitOfWork.RefreshTokens.RevokeFamilyAsync(
                current.FamilyId, RefreshTokenRevokedReason.UserDeactivated, now, cancellationToken);
            return (null, SessionExpired());
        }

        var (session, replacement) = await StartSessionAsync(user, current.FamilyId, current.Client, cancellationToken);
        current.RevokedAt = now;
        current.RevokedReason = RefreshTokenRevokedReason.Rotated;
        current.ReplacedBy = replacement;
        return (session, null);
    }

    private async Task<(Session Session, RefreshToken Token)> StartSessionAsync(
        User user, Guid familyId, ClientType client, CancellationToken cancellationToken)
    {
        var now = UtcNow();
        var secret = RefreshTokenSecret.Generate();
        var token = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = RefreshTokenSecret.Hash(secret),
            FamilyId = familyId,
            Client = client,
            CreatedAt = now,
            ExpiresAt = now + SessionLifetimes.RefreshToken,
        };
        await unitOfWork.RefreshTokens.AddAsync(token, cancellationToken);

        var accessToken = accessTokens.Issue(user);
        var session = new Session
        {
            User = new SignedInUserDto(user.Id, user.Email!, user.FullName, user.Role),
            Client = client,
            AccessToken = accessToken.Value,
            AccessTokenExpiresAt = accessToken.ExpiresAt,
            RefreshToken = secret,
            RefreshTokenExpiresAt = token.ExpiresAt,
        };
        return (session, token);
    }

    // UC-01, 2a: no token is issued until the temporary password, which the Owner also knows, has been replaced.
    private static void CheckNewPassword(User user, LoginRequest request)
    {
        var hasNewPassword = !string.IsNullOrEmpty(request.NewPassword);
        if (user.MustChangePassword && !hasNewPassword)
        {
            throw new BusinessRuleException(
                "auth.password_change_required", "Đây là mật khẩu tạm, vui lòng đặt mật khẩu mới để tiếp tục.");
        }

        if (!user.MustChangePassword && hasNewPassword)
        {
            // Ignoring it would let the user believe the password has changed.
            throw new BusinessRuleException(
                "auth.password_change_not_required", "Tài khoản này đã có mật khẩu riêng, vui lòng đăng nhập bình thường.");
        }

        if (hasNewPassword && request.NewPassword == request.Password)
        {
            throw new BusinessRuleException("auth.password_unchanged", "Mật khẩu mới phải khác mật khẩu tạm.");
        }
    }

    private async Task ReplaceTemporaryPasswordAsync(
        User user, string temporaryPassword, string newPassword, CancellationToken cancellationToken)
    {
        user.MustChangePassword = false;
        var result = await users.ChangePasswordAsync(user, temporaryPassword, newPassword);
        if (!result.Succeeded)
        {
            // The length was checked with the request, so what is left is two first sign-ins at the same moment.
            throw new ConflictException(
                "auth.password_change_conflict",
                "Không đổi được mật khẩu vì tài khoản vừa được cập nhật, vui lòng thử lại.");
        }

        await unitOfWork.RefreshTokens.RevokeAllOfUserAsync(
            user.Id, RefreshTokenRevokedReason.PasswordChanged, UtcNow(), cancellationToken);
    }

    private DateTime UtcNow() => clock.GetUtcNow().UtcDateTime;

    // One message for both cases, so nobody can find out which emails have an account (US-02).
    private static UnauthenticatedException InvalidCredentials() =>
        new("auth.invalid_credentials", "Email hoặc mật khẩu không đúng.");

    private static UnauthenticatedException SessionExpired() =>
        new("auth.session_expired", "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.");

    [LoggerMessage(LogLevel.Warning, "Refresh token reuse detected for user {UserId}; session {FamilyId} was revoked.")]
    private partial void LogTokenReuse(long userId, Guid familyId);
}
