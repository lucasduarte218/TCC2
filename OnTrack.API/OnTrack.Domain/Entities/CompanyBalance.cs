using OnTrack.Domain.Common;

namespace OnTrack.Domain.Entities;

public class CompanyBalance : AuditableEntityBase
{
    public long CompanyBalanceId { get; set; }
    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public decimal AccumulatedBalance { get; set; }
    public bool IsStale { get; set; }
}