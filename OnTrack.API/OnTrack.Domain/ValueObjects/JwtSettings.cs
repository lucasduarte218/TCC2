namespace OnTrack.Domain.ValueObjects;

public class JwtSettings
{
    public required string Key { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required int TokenDurationInMinutes { get; init; }
    public required string Algorithm { get; init; }
}