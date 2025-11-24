using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;

namespace OnTrack.Domain.Entities;

public class UserToken : EntityBase
{
    public long UserTokenId { get; set; }
    public string Token { get; set; }
    public TokenType Type { get; set; }
    public long UserId { get; set; }
    public User User { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}