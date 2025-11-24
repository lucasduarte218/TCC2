using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Domain.Entities;

public class User : AuditableEntityBase
{
    public long UserId { get; set; }
    public string Name { get; set; }
    public string Username { get; set; }
    public string? PasswordHash { get; set; }
    public string Email { get; set; }
    public string? Phone { get; set; }
    public UserType Type { get; set; }
    public UserStatus Status { get; set; }
    public Company? Company { get; set; }
    public long? CompanyId { get; set; }
    public Address? Address { get; set; }
}