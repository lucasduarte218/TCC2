using OnTrack.Domain.Common;
using System.Net;

namespace OnTrack.Domain.Entities;

public class ExternalRequestLog : EntityBase
{
    public long ExternalRequestLogId { get; set; }
    public DateTimeOffset? RequestTime { get; set; }
    public string RequestMethod { get; set; }
    public string RequestUrl { get; set; }
    public string? RequestBody { get; set; }
    public string? ResponseBody { get; set; }
    public HttpStatusCode? ResponseStatus { get; set; }
    public TimeSpan? RequestDuration { get; set; }
    public string? RequestError { get; set; }
}