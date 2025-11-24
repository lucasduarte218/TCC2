using Microsoft.AspNetCore.Mvc;

namespace OnTrack.API.Entities.Users;

public class GetUsersRequest : ApiCollectionRequest
{
    [FromQuery]
    public string? Type { get; init; }

    [FromQuery]
    public long? CompanyId { get; init; }

}