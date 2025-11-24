namespace OnTrack.API.Entities;

public class ApiResponse
{
    public required string Message { get; init; }
    public required bool Success { get; init; }
    public string? Reason { get; init; }
}