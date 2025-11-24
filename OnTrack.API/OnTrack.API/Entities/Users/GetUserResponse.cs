using OnTrack.API.Entities.Companies.Responses;
using OnTrack.Application.Entities.Address;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Users;

public class GetUserResponse
{
    public long? UserId { get; set; }
    public string? Name { get; set; }
    public string? Username { get; set; }
    public UserType? Type { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public GetCompanyResponse? Company { get; set; }
    public AddressDTO? Address { get; set; }
    public UserStatus? Status { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
}