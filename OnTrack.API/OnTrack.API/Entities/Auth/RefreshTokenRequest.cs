using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Auth;

public class RefreshTokenRequest
{
    [Required]
    public required string RefreshToken { get; set; }
}