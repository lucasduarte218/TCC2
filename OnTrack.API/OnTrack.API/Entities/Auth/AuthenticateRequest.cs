using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Auth;

public class AuthenticateRequest
{
    [Required]
    public required string Username { get; set; }
    [Required]
    public required string Password { get; set; }
}