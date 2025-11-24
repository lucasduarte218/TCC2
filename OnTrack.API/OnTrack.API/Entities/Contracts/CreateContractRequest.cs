using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Contracts;

public class CreateContractRequest
{
    public long ContractId { get; set; }
    public long CompanyId { get; set; }
    public decimal FeeAmount { get; set; }
    public BillingType BillingType { get; set; }
    public BillingPeriod BillingPeriod { get; set; }
    public int? BillingAnchorDay { get; set; }
    public DayOfWeek? BillingAnchorWeekStart { get; set; }
}