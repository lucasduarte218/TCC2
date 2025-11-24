using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using OnTrack.API.HealthChecks;

namespace OnTrack.API.Extensions;

public static class HealthCheckExtensions
{
    public static WebApplicationBuilder AddHealthChecks(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>(
                name: "database_check",
                tags: ["database", "sql", "persistence"],
                timeout: TimeSpan.FromSeconds(15));

        return builder;
    }

    public static WebApplication MapCustomHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/api/health", new HealthCheckOptions
        {
            ResponseWriter = HealthCheckResponseWriter.WriteResponse,
            AllowCachingResponses = false
        });

        return app;
    }
}