using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Infrastructure.Persistence;
using OnTrack.Infrastructure.Telemetry;
using System.Diagnostics;

namespace OnTrack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TelemetryController : ControllerBase
{
    private readonly IDataContext _dataContext;
    private readonly ActivitySource _activitySource;
    private readonly OpenTelemetrySettings _telemetrySettings;

    public TelemetryController(
        IDataContext dataContext,
        ActivitySource activitySource,
        IOptions<OpenTelemetrySettings> telemetrySettings)
    {
        _dataContext = dataContext;
        _activitySource = activitySource;
        _telemetrySettings = telemetrySettings.Value;
    }

    /// <summary>
    /// Gets telemetry information about the system
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult GetTelemetryInfo()
    {
        return Ok(new
        {
            serviceName = _telemetrySettings.ServiceName,
            serviceVersion = _telemetrySettings.ServiceVersion,
            activitySourceName = _telemetrySettings.ActivitySourceName,
            exporterEndpoint = _telemetrySettings.ExporterEndpoint,
            metricsEnabled = _telemetrySettings.EnableMetrics,
            tracingEnabled = _telemetrySettings.EnableTracing,
            samplingProbability = _telemetrySettings.SamplingProbability,
            consoleExportEnabled = _telemetrySettings.ExportConsole
        });
    }

    /// <summary>
    /// Generates a test error to demonstrate error tracking
    /// </summary>
    [HttpGet("test-error")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public ActionResult GenerateTestError()
    {
        using var activity = _activitySource.StartActivity("TestErrorActivity", ActivityKind.Internal);
        activity?.SetTag("test.error", true);
        activity?.SetTag("test.time", DateTime.UtcNow);

        throw new InvalidOperationException("This is a test exception for OpenTelemetry demonstration");
    }

    /// <summary>
    /// Creates a traced operation that queries the database
    /// </summary>
    [HttpGet("test-db-trace")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> TestDatabaseTrace(CancellationToken cancellationToken)
    {
        using var activity = _activitySource.StartActivity("TestDatabaseTracing", ActivityKind.Internal);
        
        activity?.AddEvent(new ActivityEvent("Starting database operation"));
        
        // Perform a simple database operation to trace
        var result = await _dataContext.Get<User>().CountAsync(cancellationToken);
        
        activity?.AddEvent(new ActivityEvent("Database operation completed"));
        activity?.SetTag("db.result", result);
        
        return Ok(new { userCount = result });
    }
}