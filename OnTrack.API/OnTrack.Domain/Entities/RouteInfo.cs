using OnTrack.Domain.Common;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Domain.Entities;

public class RouteInfo : EntityBase
{
    public long RouteInfoId { get; set; }
    public int DistanceInMeters { get; set; }
    public string EncodedPolyline { get; set; }
    public long Duration { get; set; }
    public Coordinate Origin { get; set; }
    public Coordinate Destination { get; set; }
}