namespace OnTrack.Domain.Common;

public interface IAuditableEntity : IEntity
{
    long? CreatedByUserId { get; set; }
    long? UpdatedByUserId { get; set; }
    long? DeletedByUserId { get; set; }
}