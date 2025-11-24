namespace OnTrack.Application.Entities.RouteCalculation;

public enum TravelMode
{
    /// <summary>
    /// No travel mode specified. Defaults to DRIVE
    /// </summary>
    TRAVEL_MODE_UNSPECIFIED = 0,
    /// <summary>
    /// Travel by passenger car
    /// </summary>
    DRIVE = 1,
    /// <summary>
    /// Travel by bicycle
    /// </summary>
    BICYCLE = 2,
    /// <summary>
    /// Travel by walking
    /// </summary>
    WALK = 3,
    /// <summary>
    /// Two-wheeled, motorized vehicle. For example, motorcycle.
    /// Note that this differs from the BICYCLE travel mode which covers human-powered mode.
    /// </summary>    
    TWO_WHEELER,
    /// <summary>
    /// Travel by public transit routes, where available
    /// </summary>
    TRANSIT
}