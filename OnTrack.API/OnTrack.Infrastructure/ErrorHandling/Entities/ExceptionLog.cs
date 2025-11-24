using OnTrack.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnTrack.Infrastructure.ErrorHandling.Entities;

public class ExceptionLog : IEntity
{
    public long ExceptionLogId { get; set; }
    public string Message { get; set; }
    public string StackTrace { get; set; }
    public string HResult { get; set; }
    public long? RequestLogId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
    public ExceptionLog? InnerExceptionExceptionLog { get; set; }
    public long? InnerExceptionExceptionLogId { get; set; }
    [NotMapped]
    public DateTimeOffset? UpdatedAt { get; set; }
    [NotMapped]
    public DateTimeOffset? DeletedAt { get; set; }
}