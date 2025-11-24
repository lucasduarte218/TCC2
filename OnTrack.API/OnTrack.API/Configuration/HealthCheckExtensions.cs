using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using OnTrack.API.HealthChecks;
using System.Diagnostics;
using System.Text.Json;

namespace OnTrack.API.Configuration;

public static class HealthCheckExtensions
{
    public static WebApplicationBuilder AddHealthChecks(this WebApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database_health_check", tags: ["database", "sql"]);

        return builder;
    }

    public static WebApplication MapCustomHealthChecks(this WebApplication app)
    {
        var activitySource = app.Services.GetRequiredService<ActivitySource>();

        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                using var activity = activitySource.StartActivity("HealthCheck", ActivityKind.Internal);
                activity?.AddTag("health_status", report.Status.ToString());

                var response = new
                {
                    Status = report.Status.ToString(),
                    Checks = report.Entries.Select(e => new
                    {
                        Component = e.Key,
                        Status = e.Value.Status.ToString(),
                        e.Value.Description
                    }),
                    report.TotalDuration
                };

                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        });

        return app;
    }
}