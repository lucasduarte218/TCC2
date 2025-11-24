using OnTrack.Application.Entities.Address;

namespace OnTrack.Application.Entities.Users;

public class UpdateUserDTO
{
    public string? Name { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public long? CompanyId { get; init; }
    public AddressDTO? Address { get; init; }
}