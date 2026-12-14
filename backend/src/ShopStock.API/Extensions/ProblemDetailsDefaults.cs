using Microsoft.AspNetCore.Http;

namespace ShopStock.API.Extensions;

internal static class ProblemDetailsDefaults
{
    /// <summary>
    /// Every error response carries a stable "code" (NFR-USE-04). Business errors set their own;
    /// framework errors (validation, unknown route, crash) get one from their status.
    /// The request ID ("traceId") is added by ASP.NET Core and also appears in the logs (NFR-MNT-05).
    /// </summary>
    public static void AddCode(ProblemDetailsContext context)
    {
        context.ProblemDetails.Extensions.TryAdd("code", context.ProblemDetails.Status switch
        {
            StatusCodes.Status400BadRequest => "validation.failed",
            StatusCodes.Status401Unauthorized => "auth.unauthenticated",
            StatusCodes.Status403Forbidden => "auth.forbidden",
            StatusCodes.Status404NotFound => "not_found",
            StatusCodes.Status405MethodNotAllowed => "method_not_allowed",
            _ => "server.error",
        });
    }
}
