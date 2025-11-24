using OnTrack.API.Entities;
using OnTrack.Application.Entities.Queries;
using System.ComponentModel;

namespace OnTrack.API.Mappers;

public static class GetItemsQueryMapper
{
    public static ApiCollectionResponse<TResponse> ToResponse<TDto, TResponse>(this GetItemsQueryResultDTO<TDto> result, Func<TDto, TResponse> mapper, string message)
    {
        return new ApiCollectionResponse<TResponse>()
        {
            Data = result.Results.Select(mapper),
            Message = message,
            Success = true,
            Offset = result.Offset,
            Limit = result.Limit,
            TotalItems = result.TotalItems
        };
    }

    public static ListSortDirection GetSortDirectionFromRequest(this ApiCollectionRequest request) => (request.SortDirection?.ToLower(System.Globalization.CultureInfo.CurrentCulture)) switch
    {
        "desc" or "descending" => ListSortDirection.Descending,
        "asc" or "ascending" or _ => ListSortDirection.Ascending,
    };
}