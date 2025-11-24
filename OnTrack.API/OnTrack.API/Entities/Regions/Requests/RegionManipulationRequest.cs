namespace OnTrack.API.Entities.Regions.Requests;

public class RegionManipulationRequest
{
    public List<CreateRegionRequest> ToCreate { get; set; } = [];
    public List<UpdateRegionRequest> ToUpdate { get; set; } = [];
    public List<string> ToDelete { get; set; } = [];
}