using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Contracts;

public class GetContractsRequest : ApiCollectionRequest
{
    public long? CompanyId { get; set; }
    public List<ContractStatus> Status { get; set; } = [];
}