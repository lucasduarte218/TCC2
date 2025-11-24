namespace OnTrack.API.Entities;

public class ApiCollectionResponse<T> : ApiResponseWithResult<IEnumerable<T>>
{
    public int Offset { get; init; }
    public int Limit { get; init; }
    public int TotalItems { get; init; }
}