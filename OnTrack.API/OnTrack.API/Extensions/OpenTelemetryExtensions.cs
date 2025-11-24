using OnTrack.Infrastructure.Telemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics;

namespace OnTrack.API.Extensions;

public static class OpenTelemetryExtensions
{
    public static WebApplicationBuilder AddOpenTelemetry(this WebApplicationBuilder builder)
    {
        var openTelemetrySettings = new OpenTelemetrySettings();
        builder.Configuration.GetSection("OpenTelemetrySettings").Bind(openTelemetrySettings);

        // Register settings for DI
        builder.Services.Configure<OpenTelemetrySettings>(
            builder.Configuration.GetSection("OpenTelemetrySettings"));

        // Create a shared resource builder
        var resourceBuilder = ResourceBuilder.CreateDefault()
            .AddService(openTelemetrySettings.ServiceName, serviceVersion: openTelemetrySettings.ServiceVersion)
            .AddTelemetrySdk()
            .AddAttributes(new Dictionary<string, object>
            {
                ["deployment.environment"] = builder.Environment.EnvironmentName,
                ["host.name"] = Environment.MachineName
            });

        // Register ActivitySource
        var activitySource = new ActivitySource(openTelemetrySettings.ActivitySourceName);
        builder.Services.AddSingleton(activitySource);

        // Configure OpenTelemetry tracing
        if (openTelemetrySettings.EnableTracing)
        {
            builder.Services.AddOpenTelemetry().WithTracing(tracerProviderBuilder =>
            {
                tracerProviderBuilder
                    .SetResourceBuilder(resourceBuilder)
                    .AddSource(openTelemetrySettings.ActivitySourceName)
                    // Add ASP.NET Core instrumentation
                    .AddAspNetCoreInstrumentation(options =>
                    {
                        options.RecordException = true;
                        options.EnrichWithHttpRequest = (activity, request) =>
                        {
                            activity.SetTag("http.request.header.user_agent", request.Headers.UserAgent.ToString());
                            activity.SetTag("http.request.method", request.Method);
                            activity.SetTag("http.request.path", request.Path);
                        };
                        options.EnrichWithHttpResponse = (activity, response) => activity.SetTag("http.response.status_code", response.StatusCode);
                        options.EnrichWithException = (activity, exception) =>
                        {
                            activity.SetTag("exception.type", exception.GetType().FullName);
                            activity.SetTag("exception.message", exception.Message);
                            activity.SetTag("exception.stacktrace", exception.StackTrace);
                        };
                        options.Filter = (httpContext) =>
                            // Don't trace health checks or swagger
                            !httpContext.Request.Path.StartsWithSegments("/health") &&
                                   !httpContext.Request.Path.StartsWithSegments("/swagger");
                    })
                    // Add Entity Framework Core instrumentation
                    .AddEntityFrameworkCoreInstrumentation(options =>
                    {
                        options.SetDbStatementForText = true;
                        options.SetDbStatementForStoredProcedure = true;
                    })
                    // Add HttpClient instrumentation
                    .AddHttpClientInstrumentation(options =>
                    {
                        options.RecordException = true;
                        options.EnrichWithException = (activity, exception) =>
                        {
                            activity.SetTag("exception.type", exception.GetType().FullName);
                            activity.SetTag("exception.message", exception.Message);
                            activity.SetTag("exception.stacktrace", exception.StackTrace);
                        };
                    })
                    .SetSampler(new TraceIdRatioBasedSampler(openTelemetrySettings.SamplingProbability));

                // Configure exporters based on settings
                if (openTelemetrySettings.ExportConsole)
                {
                    tracerProviderBuilder.AddConsoleExporter();
                }

                // Add OTLP exporter 
                tracerProviderBuilder.AddOtlpExporter(opts => opts.Endpoint = new Uri(openTelemetrySettings.ExporterEndpoint));
            });
        }

        // Configure OpenTelemetry metrics
        if (openTelemetrySettings.EnableMetrics)
        {
            builder.Services.AddOpenTelemetry().WithMetrics(metricsProviderBuilder =>
            {
                metricsProviderBuilder
                    .SetResourceBuilder(resourceBuilder)
                    .AddMeter("Microsoft.AspNetCore.Hosting")
                    .AddMeter("Microsoft.AspNetCore.Server.Kestrel")
                    .AddMeter("Microsoft.EntityFrameworkCore")
                    .AddRuntimeInstrumentation()
                    .AddProcessInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddAspNetCoreInstrumentation();

                // Configure exporters based on settings
                if (openTelemetrySettings.ExportConsole)
                {
                    metricsProviderBuilder.AddConsoleExporter();
                }

                // Add OTLP exporter
                metricsProviderBuilder.AddOtlpExporter(opts => opts.Endpoint = new Uri(openTelemetrySettings.ExporterEndpoint));
            });
        }

        return builder;
    }
}