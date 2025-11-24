using System.ComponentModel;

namespace OnTrack.Application.Entities.Queries;

public class GetItemsQueryDTO
{
    public int Limit { get; init; } = 25;
    public int Offset { get; init; } = 0;
    public string? QueryTerm { get; init; }
    public string? SortBy { get; init; }
    public ListSortDirection SortDirection { get; init; } = ListSortDirection.Ascending;
    public DateTimeOffset? StartDate { get; init; }
    public DateTimeOffset? EndDate { get; set; }
}