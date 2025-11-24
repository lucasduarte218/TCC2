using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Users;

public class CheckUsernameAvailabilityRequest
{
    [Required]
    public required string Username { get; set; }
    public string? FullName { get; set; }
}