namespace OnTrack.Application.Entities.Regions;

public class RegionManipulationDTO
{
    public List<CreateRegionDTO> ToCreate { get; set; } = [];
    public List<UpdateRegionDTO> ToUpdate { get; set; } = [];
    public List<string> ToDelete { get; set; } = [];
}
