using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Users.Requests;

public class ActivateUserRequest
{
    [Required]
    public required string Username { get; init; }
    
    [Required]
    public required string Token { get; init; }
    
    [Required]
    [MinLength(4)]
    public required string Password { get; init; }
}