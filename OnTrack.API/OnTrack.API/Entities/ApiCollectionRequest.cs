using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities;

public class ApiCollectionRequest
{
    [FromQuery]
    [Range(1, 10_000)]
    public int Limit { get; init; } = 50;

    [FromQuery]
    [Range(0, int.MaxValue)]
    public int Offset { get; init; } = 0;

    [FromQuery]
    public string? QueryTerm { get; init; }

    [FromQuery]
    public string? SortBy { get; init; }
    [FromQuery]
    public string? SortDirection { get; init; }

    [FromQuery]
    public DateTimeOffset? StartDate { get; init; }

    [FromQuery]
    public DateTimeOffset? EndDate { get; init; }
}