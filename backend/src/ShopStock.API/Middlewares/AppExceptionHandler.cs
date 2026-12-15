using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShopStock.Repositories.Exceptions;
using ShopStock.Services.Exceptions;

namespace ShopStock.API.Middlewares;

/// <summary>
/// Turns expected business errors into problem responses (RFC 9457, NFR-USE-04).
/// Anything else is left to the default handler, which answers 500 without internal details.
/// </summary>
internal sealed class AppExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (int Status, string Code, string Title)? error = exception switch
        {
            UnauthenticatedException e => (StatusCodes.Status401Unauthorized, e.Code, e.Message),
            ForbiddenException e => (StatusCodes.Status403Forbidden, e.Code, e.Message),
            NotFoundException e => (StatusCodes.Status404NotFound, e.Code, e.Message),
            ConflictException e => (StatusCodes.Status409Conflict, e.Code, e.Message),
            BusinessRuleException e => (StatusCodes.Status422UnprocessableEntity, e.Code, e.Message),

            // Safety net: a unique index refused a write that the service did not check for.
            UniqueConstraintException => (StatusCodes.Status409Conflict, "conflict.duplicate", "Dữ liệu bị trùng với một bản ghi đã có."),
            _ => null,
        };

        if (error is not { } problem)
        {
            return false;
        }

        httpContext.Response.StatusCode = problem.Status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = problem.Status,
                Title = problem.Title,
                Extensions = { ["code"] = problem.Code },
            },
        });
    }
}
