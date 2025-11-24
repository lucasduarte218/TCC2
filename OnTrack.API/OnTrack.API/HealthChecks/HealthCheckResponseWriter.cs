using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OnTrack.API.HealthChecks;

public static class HealthCheckResponseWriter
{
    private static readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };
    public static Task WriteResponse(HttpContext context, HealthReport healthReport)
    {
        context.Response.ContentType = "application/json";

        var healthCheckResponse = new
        {
            success = true,
            status = healthReport.Status,
            totalDuration = healthReport.TotalDuration.TotalMilliseconds,
            checks = healthReport.Entries.Select(entry => new
            {
                name = entry.Key,
                description = entry.Value.Description,
                status = entry.Value.Status,
                duration = entry.Value.Duration.TotalMilliseconds,
                data = entry.Value.Data.Count > 0 ? entry.Value.Data.ToDictionary(kvp => kvp.Key, kvp => kvp.Value) : null
            })
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(healthCheckResponse, options));
    }
}