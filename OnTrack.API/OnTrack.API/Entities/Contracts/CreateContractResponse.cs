using OnTrack.Application.Entities.Contracts;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Contracts;

public class CreateContractResponse
{
    public required long ContractId { get; set; }
    public required ContractStatus Status { get; set; }
    public required decimal FeeAmount { get; set; }
    public required BillingType BillingType { get; set; }
    public required BillingPeriod BillingPeriod { get; set; }
}