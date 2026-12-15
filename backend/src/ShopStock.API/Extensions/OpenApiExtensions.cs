using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace ShopStock.API.Extensions;

internal static class OpenApiExtensions
{
    private const string SchemeName = "Bearer";

    /// <summary>API docs that know about the access token, so calls can be tried out from /scalar.</summary>
    public static IServiceCollection AddApiDocs(this IServiceCollection services) =>
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes[SchemeName] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                };
                return Task.CompletedTask;
            });

            // Every call needs the token, except the ones marked [AllowAnonymous]: the same rule the API applies.
            options.AddOperationTransformer((operation, context, _) =>
            {
                var isOpen = context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any();
                if (!isOpen)
                {
                    operation.Security =
                    [
                        new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference(SchemeName, context.Document)] = [],
                        },
                    ];
                }

                return Task.CompletedTask;
            });
        });

    /// <summary>The docs page at /scalar (NFR-MNT-03), without the vendor's toolbar, AI chat and usage statistics.</summary>
    public static void MapApiDocs(this WebApplication app)
    {
        app.MapOpenApi().AllowAnonymous();
        app.MapScalarApiReference(options => options
                .HideDeveloperTools()
                .DisableAgent()
                .DisableTelemetry())
            .AllowAnonymous();
    }
}
