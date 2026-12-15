using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ShopStock.IntegrationTests.Infrastructure;
using ShopStock.Repositories.Entities;
using ShopStock.Repositories.Entities.Enums;

namespace ShopStock.IntegrationTests;

// UC-01, US-02, FR-AUTH-01, FR-AUTH-02, NFR-SEC-02: sign-in, refresh and sign-out on a real database.
public sealed class AuthEndpointTests(DatabaseFixture database) : IAsyncLifetime
{
    private sealed record UserBody(long Id, string Email, string FullName, string Role);

    private sealed record SessionBody(UserBody User, string AccessToken, DateTime AccessTokenExpiresAt, string? RefreshToken);

    private sealed record ProblemBody(int Status, string Title, string Code);

    private readonly AdjustableClock _clock = new();
    private ShopStockApiFactory _api = null!;
    private HttpClient _client = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    public ValueTask InitializeAsync()
    {
        _api = new ShopStockApiFactory(database.ConnectionString, _clock);
        // Cookies are read and sent by hand, so the tests see exactly what travels.
        _client = _api.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        return ValueTask.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _api.DisposeAsync();
    }

    // ---- Sign-in

    [Fact]
    public async Task Web_gets_the_refresh_token_only_as_a_protected_cookie()
    {
        var user = await database.AddUserAsync(UserRole.Warehouse);

        var response = await LoginAsync(user.Email!, client: "web");
        var session = await ReadSessionAsync(response);

        Assert.Equal(new UserBody(user.Id, user.Email!, user.FullName, "warehouse"), session.User);
        Assert.Null(session.RefreshToken);

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("shopstock_refresh=", cookie, StringComparison.Ordinal);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/auth", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.True(response.Headers.CacheControl?.NoStore);
    }

    [Fact]
    public async Task Mobile_gets_the_refresh_token_in_the_body_and_the_database_holds_only_its_hash()
    {
        var user = await database.AddUserAsync();

        var response = await LoginAsync(user.Email!);
        var session = await ReadSessionAsync(response);

        Assert.False(response.Headers.Contains("Set-Cookie"));
        Assert.NotNull(session.RefreshToken);

        var stored = Assert.Single(await TokensOfAsync(user));
        Assert.Equal(64, stored.TokenHash.Length);
        Assert.NotEqual(session.RefreshToken, stored.TokenHash);
        Assert.Equal(ClientType.Mobile, stored.Client);
    }

    [Fact]
    public async Task The_email_is_matched_without_case_or_surrounding_spaces()
    {
        var user = await database.AddUserAsync();

        var response = await LoginAsync($"  {user.Email!.ToUpperInvariant()} ");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_give_the_same_answer()
    {
        var user = await database.AddUserAsync();

        var wrongPassword = await ReadProblemAsync(await LoginAsync(user.Email!, "not the password"));
        var unknownEmail = await ReadProblemAsync(await LoginAsync("nobody@example.test"));

        Assert.Equal(new ProblemBody(401, "Email hoặc mật khẩu không đúng.", "auth.invalid_credentials"), wrongPassword);
        Assert.Equal(wrongPassword, unknownEmail);
    }

    [Fact]
    public async Task A_deactivated_account_is_named_only_to_someone_who_knows_its_password()
    {
        var user = await database.AddUserAsync(isActive: false);

        var rightPassword = await ReadProblemAsync(await LoginAsync(user.Email!));
        var wrongPassword = await ReadProblemAsync(await LoginAsync(user.Email!, "not the password"));

        Assert.Equal((403, "auth.account_disabled"), (rightPassword.Status, rightPassword.Code));
        Assert.Equal((401, "auth.invalid_credentials"), (wrongPassword.Status, wrongPassword.Code));
    }

    [Fact]
    public async Task First_sign_in_needs_a_new_password_before_any_token_is_issued()
    {
        const string newPassword = "my own password";
        var user = await database.AddUserAsync(mustChangePassword: true);

        var refused = await ReadProblemAsync(await LoginAsync(user.Email!));
        Assert.Equal((422, "auth.password_change_required"), (refused.Status, refused.Code));
        Assert.Empty(await TokensOfAsync(user));

        var same = await ReadProblemAsync(await LoginAsync(user.Email!, newPassword: TestUsers.Password));
        Assert.Equal("auth.password_unchanged", same.Code);

        var tooShort = await ReadProblemAsync(await LoginAsync(user.Email!, newPassword: "short"));
        Assert.Equal((400, "validation.failed"), (tooShort.Status, tooShort.Code));

        var changed = await LoginAsync(user.Email!, newPassword: newPassword);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);

        // The temporary password is dead; the new one works without further questions.
        Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(user.Email!)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await LoginAsync(user.Email!, newPassword)).StatusCode);
    }

    [Fact]
    public async Task Sign_in_is_not_a_back_door_for_changing_a_normal_password()
    {
        var user = await database.AddUserAsync();

        var problem = await ReadProblemAsync(await LoginAsync(user.Email!, newPassword: "another password"));

        Assert.Equal((422, "auth.password_change_not_required"), (problem.Status, problem.Code));
        Assert.Equal(HttpStatusCode.OK, (await LoginAsync(user.Email!)).StatusCode);
    }

    // ---- Access token

    [Fact]
    public async Task The_access_token_opens_the_api_for_15_minutes()
    {
        var user = await database.AddUserAsync();

        var session = await ReadSessionAsync(await LoginAsync(user.Email!));

        Assert.Equal(HttpStatusCode.OK, await GetWarehousesAsync(session.AccessToken));
        var remaining = session.AccessTokenExpiresAt - _clock.GetUtcNow().UtcDateTime;
        Assert.InRange(remaining, TimeSpan.FromMinutes(14), TimeSpan.FromMinutes(15));
    }

    [Fact]
    public async Task An_expired_access_token_is_refused()
    {
        var user = await database.AddUserAsync();
        _clock.Advance(TimeSpan.FromMinutes(-15) - TimeSpan.FromSeconds(1)); // signed in just over 15 minutes ago

        var session = await ReadSessionAsync(await LoginAsync(user.Email!));

        Assert.Equal(HttpStatusCode.Unauthorized, await GetWarehousesAsync(session.AccessToken));
    }

    [Fact]
    public async Task An_access_token_signed_with_another_key_is_refused()
    {
        var user = await database.AddUserAsync();
        await using var otherApi = new ShopStockApiFactory(database.ConnectionString, signingKey: new string('x', 32));
        using var otherClient = otherApi.CreateClient();

        var response = await otherClient.PostAsJsonAsync(
            "/api/auth/login", new { email = user.Email, password = TestUsers.Password, client = "mobile" }, Cancel);
        var session = await ReadSessionAsync(response);

        Assert.Equal(HttpStatusCode.Unauthorized, await GetWarehousesAsync(session.AccessToken));
    }

    [Fact]
    public async Task The_api_does_not_start_with_a_weak_signing_key()
    {
        await using var api = new ShopStockApiFactory(database.ConnectionString, signingKey: "too short");

        Assert.Throws<OptionsValidationException>(() => api.CreateClient());
    }

    // ---- Refresh

    [Fact]
    public async Task Web_refreshes_with_the_cookie_alone()
    {
        var user = await database.AddUserAsync();
        var login = await LoginAsync(user.Email!, client: "web");

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh");
        request.Headers.Add("Cookie", RefreshCookieOf(login));
        var refreshed = await _client.SendAsync(request, Cancel);

        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        Assert.Null((await ReadSessionAsync(refreshed)).RefreshToken);
        Assert.NotEqual(RefreshCookieOf(login), RefreshCookieOf(refreshed));
    }

    [Fact]
    public async Task Refreshing_without_or_with_an_unknown_token_is_refused()
    {
        var none = await ReadProblemAsync(await _client.PostAsync("/api/auth/refresh", content: null, Cancel));
        var unknown = await ReadProblemAsync(await RefreshAsync("made-up"));

        Assert.Equal((401, "auth.session_expired"), (none.Status, none.Code));
        Assert.Equal(none, unknown);
    }

    [Fact]
    public async Task Two_tabs_refreshing_at_once_get_one_new_token_and_stay_signed_in()
    {
        var user = await database.AddUserAsync();
        var first = await ReadSessionAsync(await LoginAsync(user.Email!));

        // Hold the token's row until both requests are waiting for it, so they really do meet on every run.
        await using var context = database.CreateContext();
        await using var blocker = await context.Database.BeginTransactionAsync(Cancel);
        await context.Database.ExecuteSqlAsync($"SELECT 1 FROM refresh_tokens WHERE user_id = {user.Id} FOR UPDATE", Cancel);
        var tabs = new[] { RefreshAsync(first.RefreshToken!), RefreshAsync(first.RefreshToken!) };
        await WaitForBlockedConnectionsAsync(tabs.Length);
        await blocker.CommitAsync(Cancel);
        var responses = await Task.WhenAll(tabs);

        var winner = Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        var loser = Assert.Single(responses, response => response != winner);
        Assert.Equal("auth.refresh_token_already_used", (await ReadProblemAsync(loser)).Code);

        var second = await ReadSessionAsync(winner);
        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(second.RefreshToken!)).StatusCode);
    }

    [Fact]
    public async Task Reusing_an_old_token_later_ends_the_whole_session()
    {
        var user = await database.AddUserAsync();
        var stolen = await ReadSessionAsync(await LoginAsync(user.Email!));
        var current = await ReadSessionAsync(await RefreshAsync(stolen.RefreshToken!));
        var otherDevice = await ReadSessionAsync(await LoginAsync(user.Email!));

        _clock.Advance(TimeSpan.FromMinutes(1));

        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(stolen.RefreshToken!)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(current.RefreshToken!)).StatusCode);
        Assert.Contains(await TokensOfAsync(user), token => token.RevokedReason == RefreshTokenRevokedReason.ReuseDetected);

        // Another sign-in of the same person is a different session and is left alone.
        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(otherDevice.RefreshToken!)).StatusCode);
    }

    [Fact]
    public async Task A_session_lasts_while_it_is_used_and_ends_after_7_days_without_use()
    {
        var user = await database.AddUserAsync();
        var session = await ReadSessionAsync(await LoginAsync(user.Email!));

        _clock.Advance(TimeSpan.FromDays(6));
        session = await ReadSessionAsync(await RefreshAsync(session.RefreshToken!));
        _clock.Advance(TimeSpan.FromDays(6));
        session = await ReadSessionAsync(await RefreshAsync(session.RefreshToken!));
        _clock.Advance(TimeSpan.FromDays(7));

        var problem = await ReadProblemAsync(await RefreshAsync(session.RefreshToken!));
        Assert.Equal((401, "auth.session_expired"), (problem.Status, problem.Code));
    }

    [Fact]
    public async Task A_new_role_applies_at_the_next_refresh()
    {
        var user = await database.AddUserAsync(UserRole.Sales);
        var session = await ReadSessionAsync(await LoginAsync(user.Email!));
        await UpdateUserAsync(user, stored => stored.Role = UserRole.Owner);

        var refreshed = await ReadSessionAsync(await RefreshAsync(session.RefreshToken!));

        Assert.Equal("owner", refreshed.User.Role);
    }

    [Fact]
    public async Task A_deactivated_user_cannot_refresh()
    {
        var user = await database.AddUserAsync();
        var session = await ReadSessionAsync(await LoginAsync(user.Email!));
        await UpdateUserAsync(user, stored => stored.IsActive = false);

        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(session.RefreshToken!)).StatusCode);

        var token = Assert.Single(await TokensOfAsync(user));
        Assert.Equal(RefreshTokenRevokedReason.UserDeactivated, token.RevokedReason);
    }

    // ---- Sign-out

    [Fact]
    public async Task Sign_out_ends_this_session_and_not_the_one_on_another_device()
    {
        var user = await database.AddUserAsync();
        var here = await ReadSessionAsync(await LoginAsync(user.Email!));
        var otherDevice = await ReadSessionAsync(await LoginAsync(user.Email!));

        var response = await LogoutAsync(here.AccessToken, here.RefreshToken!);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await RefreshAsync(here.RefreshToken!)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(otherDevice.RefreshToken!)).StatusCode);
    }

    [Fact]
    public async Task Nobody_can_sign_out_someone_else()
    {
        var victim = await ReadSessionAsync(await LoginAsync((await database.AddUserAsync()).Email!));
        var attacker = await ReadSessionAsync(await LoginAsync((await database.AddUserAsync()).Email!));

        await LogoutAsync(attacker.AccessToken, victim.RefreshToken!);

        Assert.Equal(HttpStatusCode.OK, (await RefreshAsync(victim.RefreshToken!)).StatusCode);
    }

    // ---- Helpers

    private Task<HttpResponseMessage> LoginAsync(
        string email, string password = TestUsers.Password, string? newPassword = null, string client = "mobile") =>
        _client.PostAsJsonAsync("/api/auth/login", new { email, password, newPassword, client }, Cancel);

    private Task<HttpResponseMessage> RefreshAsync(string refreshToken) =>
        _client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken }, Cancel);

    private async Task<HttpResponseMessage> LogoutAsync(string accessToken, string refreshToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout")
        {
            Content = JsonContent.Create(new { refreshToken }),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return await _client.SendAsync(request, Cancel);
    }

    private async Task<HttpStatusCode> GetWarehousesAsync(string accessToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/warehouses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await _client.SendAsync(request, Cancel);
        return response.StatusCode;
    }

    private static async Task<SessionBody> ReadSessionAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<SessionBody>(Cancel))!;
    }

    private static async Task<ProblemBody> ReadProblemAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ProblemBody>(Cancel))!;

    private async Task WaitForBlockedConnectionsAsync(int count)
    {
        // Its own connection: inside a transaction PostgreSQL keeps showing the first pg_stat_activity it read.
        await using var context = database.CreateContext();
        for (var attempt = 0; attempt < 200; attempt++)
        {
            var blocked = await context.Database
                .SqlQuery<int>($"""
                    SELECT count(*)::int AS "Value" FROM pg_stat_activity
                    WHERE datname = current_database() AND cardinality(pg_blocking_pids(pid)) > 0
                    """)
                .SingleAsync(Cancel);
            if (blocked >= count)
            {
                return;
            }

            await Task.Delay(50, Cancel);
        }

        Assert.Fail($"Expected {count} requests to wait for the locked row.");
    }

    private static string RefreshCookieOf(HttpResponseMessage response) =>
        Assert.Single(response.Headers.GetValues("Set-Cookie")).Split(';')[0];

    private async Task<List<RefreshToken>> TokensOfAsync(User user)
    {
        await using var context = database.CreateContext();
        return await context.RefreshTokens.AsNoTracking().Where(token => token.UserId == user.Id).ToListAsync(Cancel);
    }

    private async Task UpdateUserAsync(User user, Action<User> change)
    {
        await using var context = database.CreateContext();
        change(await context.Users.SingleAsync(stored => stored.Id == user.Id, Cancel));
        await context.SaveChangesAsync(Cancel);
    }
}
