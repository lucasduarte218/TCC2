using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Companies;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Users;

public class GetUserResultDTO
{
    public long? UserId { get; set; }
    public string Name { get; set; } = null!;
    public string Username { get; set; } = null!;
    public UserType? Type { get; set; }
    public UserStatus? Status { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public GetCompanyResultDTO? Company { get; set; }
    public AddressDTO? Address { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
}