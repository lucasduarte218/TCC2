namespace OnTrack.Application.Entities.RouteCalculation;

public class RoutePriceCalculationResultDTO
{
    public required RouteDetailsDTO RouteDetails { get; set; }
    public required decimal Price { get; set; }
    public required DateTimeOffset CaculatedAt { get; set; }
}