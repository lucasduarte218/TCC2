using OnTrack.Domain.Common;

namespace OnTrack.Domain.Entities;

public class RefreshToken : EntityBase
{
    public long RefreshTokenId { get; set; }
    public string Token { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public long UserId { get; set; }
    public User User { get; set; }
}