using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;

namespace OnTrack.Domain.Entities;

public class Contract : AuditableEntityBase
{
    public long ContractId { get; set; }
    public long CompanyId { get; set; }
    public Company Company { get; set; }
    public decimal FeeAmount { get; set; }
    public BillingType BillingType { get; set; }
    public BillingPeriod BillingPeriod { get; set; }
    public ContractStatus Status { get; set; }
    public int? BillingAnchorDay { get; set; }
    public DayOfWeek? BillingAnchorWeekStart { get; set; }
}