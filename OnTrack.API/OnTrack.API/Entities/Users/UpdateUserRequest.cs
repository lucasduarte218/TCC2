using OnTrack.Domain.Entities;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.API.Entities.Users;

public class UpdateUserRequest
{
    public string? Name { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public long? CompanyId { get; init; }
    public Address? Address { get; init; }
}
