namespace OnTrack.API.Entities.Users;

public class CheckUsernameAvailabilityResponse
{
    public required bool IsAvailable { get; init; }
    public List<string> Suggestions { get; set; } = [];
}