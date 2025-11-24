using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Users.Requests;

public class CreateUserRequest
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public UserType? Type { get; set; }
    public long? CompanyId { get; set; }
    public string? Phone { get; set; }
}