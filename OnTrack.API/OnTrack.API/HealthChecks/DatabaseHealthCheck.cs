using Microsoft.Extensions.Diagnostics.HealthChecks;
using OnTrack.Infrastructure.Persistence;
using System.Diagnostics;

namespace OnTrack.API.HealthChecks;

public class DatabaseHealthCheck(DataContext dbContext, ILogger<DatabaseHealthCheck> logger, ActivitySource activitySource) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        using var activity = activitySource.StartActivity("DatabaseHealthCheck", ActivityKind.Internal);

        try
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            activity?.AddEvent(new ActivityEvent("Starting database connection check"));

            bool canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);

            stopwatch.Stop();

            if (canConnect)
            {
                activity?.AddEvent(new ActivityEvent("Database connection successful"));
                activity?.SetTag("db.connection_status", "healthy");
                activity?.SetTag("db.response_time_ms", stopwatch.ElapsedMilliseconds);

                return HealthCheckResult.Healthy(
                    "Database connection is healthy",
                    new Dictionary<string, object>
                    {
                        { "responseTime", stopwatch.ElapsedMilliseconds }
                    });
            }
            else
            {
                activity?.SetStatus(ActivityStatusCode.Error, "Database connection failed");
                activity?.SetTag("db.connection_status", "unhealthy");
                activity?.SetTag("db.response_time_ms", stopwatch.ElapsedMilliseconds);

                return HealthCheckResult.Unhealthy(
                    "Unable to connect to the database",
                    null,
                    new Dictionary<string, object>
                    {
                        { "responseTime", stopwatch.ElapsedMilliseconds }
                    });
            }
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            activity?.SetTag("error", true);
            activity?.SetTag("error.type", ex.GetType().FullName);
            activity?.SetTag("error.message", ex.Message);
            activity?.SetTag("error.stack_trace", ex.StackTrace);

            logger.LogError(ex, "Exception occurred while checking database health");

            return HealthCheckResult.Unhealthy(
                "Exception during database health check",
                ex,
                new Dictionary<string, object>
                {
                    { "exceptionMessage", ex.Message },
                    { "exceptionType", ex.GetType().Name }
                });
        }
    }
}