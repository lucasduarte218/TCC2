using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Users;

public class CreateUserDTO
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Username { get; set; }
    public required UserType Type { get; set; }
    public long? CompanyId { get; set; }
    public string? Phone { get; set; }
}