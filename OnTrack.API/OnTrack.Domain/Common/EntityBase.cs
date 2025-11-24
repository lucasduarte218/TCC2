namespace OnTrack.Domain.Common;

public class EntityBase : IEntity
{
    public virtual DateTimeOffset CreatedAt { get; set; }
    public virtual DateTimeOffset? UpdatedAt { get; set; }
    public virtual DateTimeOffset? DeletedAt { get; set; }
}