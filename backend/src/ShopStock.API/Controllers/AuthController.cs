using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using ShopStock.API.Extensions;
using ShopStock.API.Models;
using ShopStock.Repositories.Entities.Enums;
using ShopStock.Services.DTOs.Auth;
using ShopStock.Services.Interfaces;

namespace ShopStock.API.Controllers;

/// <summary>
/// Sign-in, refresh and sign-out (FR-AUTH-01, FR-AUTH-02). The same API serves web and mobile; only the way the
/// refresh token travels differs, and that is an HTTP matter, so it is handled here and not in the service.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)] // answers hold tokens
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    private const string RefreshCookieName = "shopstock_refresh";

    /// <summary>Signs in. A first sign-in with a temporary password must also send a new password.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<SessionResponse> Login(LoginRequest request, CancellationToken cancellationToken) =>
        ToResponse(await authService.LoginAsync(request, cancellationToken));

    /// <summary>Trades the refresh token (cookie on web, body on mobile) for new tokens.</summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType<SessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<SessionResponse> Refresh(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RefreshTokenRequest? request,
        CancellationToken cancellationToken) =>
        ToResponse(await authService.RefreshAsync(ReadRefreshToken(request), cancellationToken));

    /// <summary>Ends this session. Other devices stay signed in.</summary>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RefreshTokenRequest? request,
        CancellationToken cancellationToken)
    {
        await authService.LogoutAsync(User.GetUserId(), ReadRefreshToken(request), cancellationToken);
        Response.Cookies.Delete(RefreshCookieName, RefreshCookie());
        return NoContent();
    }

    private string? ReadRefreshToken(RefreshTokenRequest? request) =>
        request?.RefreshToken ?? Request.Cookies[RefreshCookieName];

    private SessionResponse ToResponse(Session session)
    {
        var isWeb = session.Client == ClientType.Web;
        if (isWeb)
        {
            Response.Cookies.Append(RefreshCookieName, session.RefreshToken, RefreshCookie(session.RefreshTokenExpiresAt));
        }

        return new SessionResponse
        {
            User = session.User,
            AccessToken = session.AccessToken,
            AccessTokenExpiresAt = session.AccessTokenExpiresAt,
            RefreshToken = isWeb ? null : session.RefreshToken,
        };
    }

    private static CookieOptions RefreshCookie(DateTime? expiresAt = null) => new()
    {
        HttpOnly = true, // JavaScript, and so an XSS attack, cannot read it
        Secure = true, // HTTPS only (browsers make an exception for localhost)
        SameSite = SameSiteMode.Strict, // never sent from another website, which stops CSRF
        Path = "/api/auth", // not sent with ordinary API calls
        Expires = expiresAt,
    };
}
