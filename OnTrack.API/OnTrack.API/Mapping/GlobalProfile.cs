using AutoMapper;
using OnTrack.API.Mapping.Converters;
using System.ComponentModel;

namespace OnTrack.API.Mapping;

public class GlobalProfile : Profile
{
    public GlobalProfile()
    {
        CreateMap<string, ListSortDirection>().ConvertUsing<StringToSortDirectionConverter>();
    }
}
