namespace OnTrack.Application.Entities.Users;

public class CheckUsernameAvailabilityResultDTO
{
    public required bool IsAvailable { get; set; }
    public List<string> Suggestions { get; init; } = [];
}