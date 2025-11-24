namespace OnTrack.Infrastructure.Telemetry;

public class OpenTelemetrySettings
{
    public string ServiceName { get; set; } = "OnTrackAPI";
    public string ServiceVersion { get; set; } = "1.0.0";
    public string ActivitySourceName { get; set; } = "OnTrack.Telemetry";
    public string ExporterEndpoint { get; set; } = "http://localhost:4317";
    public bool ExportConsole { get; set; } = false;
    public bool EnableMetrics { get; set; } = true;
    public bool EnableTracing { get; set; } = true;
    public double SamplingProbability { get; set; } = 1.0;
}