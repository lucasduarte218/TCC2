using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Contracts;

public class GetContractResultDTO
{
    public long ContractId { get; set; }
    public long CompanyId { get; set; }
    public decimal FeeAmount { get; set; }
    public BillingType BillingType { get; set; }
    public BillingPeriod BillingPeriod { get; set; }
    public ContractStatus Status { get; set; }
    public int? BillingAnchorDay { get; set; }
    public DayOfWeek? BillingAnchorWeekStart { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}