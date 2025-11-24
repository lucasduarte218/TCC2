namespace OnTrack.Domain.Common;

public class AuditableEntityBase : EntityBase, IAuditableEntity
{
    public virtual long? CreatedByUserId { get; set; }
    public virtual long? UpdatedByUserId { get; set; }
    public virtual long? DeletedByUserId { get; set; }
}