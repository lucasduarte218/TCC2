using OnTrack.Application.Entities.Queries;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Contracts;

public class QueryContractsDTO : GetItemsQueryDTO
{
    public required long? CompanyId { get; set; }
    public List<ContractStatus> Status { get; set; } = [];
}