using OnTrack.API.Entities.Routes;
using OnTrack.Application.Entities.RouteCalculation;

namespace OnTrack.API.Mappers;

public static class RouteMapper
{
    public static RouteCalculationResponse ToResponse(this RouteCalculationResult result)
    {
        return new()
        {
            DistanceInMeters = result.DistanceInMeters!.Value,
            Duration = result.Duration!.Value,
            EncodedPolyline = result.EncodedPolyline!,
            Origin = new Application.Entities.Address.AddressDTO()
            {
                Latitude = result.Origin!.Latitude,
                Longitude = result.Origin.Longitude,
                City = result.Origin.City,
                Complement = result.Origin.Complement,
                District = result.Origin.District,
                Number = result.Origin.Number,
                PostalCode = result.Origin.PostalCode,
                Reference = result.Origin.Reference,
                State = result.Origin.State,
                Street = result.Origin.Street,
            },
            Destination = new Application.Entities.Address.AddressDTO
            {
                Latitude = result.Destination!.Latitude,
                Longitude = result.Destination.Longitude,
                City = result.Destination.City,
                Complement = result.Destination.Complement,
                District = result.Destination.District,
                Number = result.Destination.Number,
                PostalCode = result.Destination.PostalCode,
                Reference = result.Destination.Reference,
                State = result.Destination.State,
                Street = result.Destination.Street,
            }
        };
    }

    public static RouteInfoDetailsResponse ToResponse(this RouteInfoDetailsDTO dto)
    {
        return new RouteInfoDetailsResponse()
        {
            CalculatedAt = dto.CalculatedAt,
            DistanceInMeters = dto.DistanceInMeters,
            Duration = dto.Duration,
            EncodedPolyline = dto.EncodedPolyline,
            Price = dto.Price
        };
    }
}