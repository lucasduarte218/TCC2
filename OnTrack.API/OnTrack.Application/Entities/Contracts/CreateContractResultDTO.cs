using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Contracts;

public class CreateContractResultDTO
{
    public required long ContractId { get; set; }
    public required ContractStatus Status { get; set; }
    public required decimal FeeAmount { get; set; }
    public required BillingType BillingType { get; set; }
    public required BillingPeriod BillingPeriod { get; set; }
    public int? BillingAnchorDay { get; set; }
    public DayOfWeek? BillingAnchorWeekStart { get; set; }
}