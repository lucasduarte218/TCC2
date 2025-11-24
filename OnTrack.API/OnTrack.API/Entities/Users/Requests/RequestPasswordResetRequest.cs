using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Users.Requests;

public class RequestPasswordResetRequest
{
    [Required]
    public required string Username { get; init; }
}