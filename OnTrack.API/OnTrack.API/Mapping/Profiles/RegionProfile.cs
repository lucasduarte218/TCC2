using AutoMapper;
using OnTrack.API.Entities.Regions.Requests;
using OnTrack.API.Entities.Regions.Responses;
using OnTrack.Application.Entities.Regions;

namespace OnTrack.API.Mapping.Profiles;

public class RegionProfile : Profile
{
    public RegionProfile()
    {        
        CreateMap<RegionManipulationRequest, RegionManipulationDTO>();
        CreateMap<CreateRegionRequest, CreateRegionDTO>();
        CreateMap<UpdateRegionRequest, UpdateRegionDTO>();

        
        CreateMap<RegionDTO, RegionResponse>();
        CreateMap<RegionManipulationResultDTO, RegionManipulationResponse>();
    }
}
