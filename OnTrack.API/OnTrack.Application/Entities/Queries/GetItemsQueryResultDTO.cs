using System.Collections;

namespace OnTrack.Application.Entities.Queries;

public abstract class GetItemsQueryResultDTO
{    
    public virtual required int Limit { get; set; }
    public virtual required int Offset { get; set; }
    public virtual int TotalItems { get; set; }
}

public class GetItemsQueryResultDTO<T> : GetItemsQueryResultDTO
{
    public required List<T> Results { get; set; } = [];    
}