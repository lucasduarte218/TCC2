using AutoMapper;
using OnTrack.API.Entities.Companies.Requests;
using OnTrack.API.Entities.Companies.Responses;
using OnTrack.Application.Entities.Companies;

namespace OnTrack.API.Mapping.Profiles;

public class CompanyProfile : Profile
{
    public CompanyProfile()
    {
        CreateMap<GetCompanyResultDTO, GetCompanyResponse>();
        CreateMap<CreateCompanyRequest, CreateCompanyDTO>();
        CreateMap<UpdateCompanyRequest, UpdateCompanyDTO>();
        CreateMap<GetCompaniesRequest, QueryCompaniesDTO>();
        CreateMap<CreateCompanyResultDTO, CreateCompanyResponse>();
        CreateMap<UpdateCompanyResultDTO, UpdateCompanyResponse>();
        CreateMap<GetCompanyResultDTO, GetCompanyResponse>();
    }
}
