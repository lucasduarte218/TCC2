namespace OnTrack.API.Entities.Companies.Requests;

public class GetCompaniesRequest : ApiCollectionRequest
{
    public string? CompanyName { get; set; }
}
