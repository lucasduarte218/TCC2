namespace OnTrack.API.Entities;

public class ApiResponseWithResult<T> : ApiResponse
{
    public required T Data { get; init; }
}