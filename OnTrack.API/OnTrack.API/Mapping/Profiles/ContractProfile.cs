using AutoMapper;
using OnTrack.API.Entities.Contracts;
using OnTrack.Application.Entities.Contracts;

namespace OnTrack.API.Mapping.Profiles;

public class ContractProfile : Profile
{
    public ContractProfile()
    {
        CreateMap<CreateContractRequest, CreateContractDTO>();
        CreateMap<GetContractsRequest, QueryContractsDTO>();
        CreateMap<CreateContractResultDTO, CreateContractResponse>();
        CreateMap<GetContractResultDTO, GetContractResponse>();
    }
}