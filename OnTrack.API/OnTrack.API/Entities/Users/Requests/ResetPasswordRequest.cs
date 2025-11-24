using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Users.Requests;

public class ResetPasswordRequest
{
    [Required]
    public required string Username { get; init; }
    
    [Required]
    public required string Token { get; init; }
    
    [Required]
    [MinLength(4)]
    public required string NewPassword { get; init; }
    
    [Required]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
    public required string ConfirmPassword { get; init; }
}