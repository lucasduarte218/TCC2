namespace OnTrack.Application.Entities.Users;

public class CheckUsernameAvailabilityDTO
{
    public required string Username { get; set; }
    public string? FullName { get; set; }
}