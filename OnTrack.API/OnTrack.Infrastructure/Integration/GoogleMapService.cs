using Microsoft.Extensions.Options;
using OnTrack.Application.Entities.RouteCalculation;
using OnTrack.Application.Interfaces.Mapping;
using OnTrack.Application.Interfaces.Services;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.ValueObjects;
using OnTrack.Infrastructure.Integration.Entities;
using OnTrack.Infrastructure.Integration.Entities.GeoCode;
using OnTrack.Infrastructure.Integration.Settings;
using System.Collections.Specialized;
using System.Globalization;
using System.Text.Json;

namespace OnTrack.Infrastructure.Integration;

public class GoogleMapService(IDataContext dataContext,
                              IExternalRequestService externalRequestService,
                              IOptions<GoogleMapSettings> settings) : IMapService
{
    private readonly GoogleMapSettings _settings = settings.Value;

    public async Task<RouteCalculationResult> CalculateRouteAsync(RouteCalculationParameters parameters, CancellationToken cancellationToken)
    {
        RouteCalculationAddress origin = new()
        {
            Latitude = parameters.Origin.Latitude,
            Longitude = parameters.Origin.Longitude,
        };

        RouteCalculationAddress destination = new()
        {
            Latitude = parameters.Destination.Latitude,
            Longitude = parameters.Destination.Longitude,
        };

        if (parameters.IncludeOriginAddress)
        {
            RouteCalculationAddress[] originAddresses = await GeocodeAsync(parameters.Origin, cancellationToken);
            if (originAddresses.Length > 0)
            {
                origin = originAddresses[0];
            }
        }
        if (parameters.IncludeDestinationAddress)
        {
            RouteCalculationAddress[] destinationAddresses = await GeocodeAsync(parameters.Destination, cancellationToken);
            if (destinationAddresses.Length > 0)
            {
                destination = destinationAddresses[0];
            }
        }

        RouteInfo? existingResult = await FindExistingRouteCalculationAsync(origin, destination, cancellationToken);

        if (existingResult is not null)
        {
            return new()
            {
                DistanceInMeters = existingResult.DistanceInMeters,
                Duration = TimeSpan.FromSeconds(existingResult.Duration),
                EncodedPolyline = existingResult.EncodedPolyline,
                Origin = origin,
                Destination = destination,
                IsSuccess = true
            };
        }

        return await ExecuteRouteCalculationAsync(origin, destination, cancellationToken);
    }

    public async Task<RouteCalculationResult> CalculateRouteAsync(string originAddress, string destinationAddress, CancellationToken cancellationToken)
    {
        RouteCalculationAddress[] originAddresses = await GeocodeAsync(originAddress, cancellationToken);

        if (originAddresses.Length == 0)
        {
            return new RouteCalculationResult
            {
                IsSuccess = false
            };
        }

        RouteCalculationAddress[] destinationAddresses = await GeocodeAsync(destinationAddress, cancellationToken);

        if (destinationAddresses.Length == 0)
        {
            return new RouteCalculationResult()
            {
                IsSuccess = false,
            };
        }

        RouteInfo? existingResult = await FindExistingRouteCalculationAsync(originAddresses[0], destinationAddresses[0], cancellationToken);

        if (existingResult is not null)
        {
            return new()
            {
                DistanceInMeters = existingResult.DistanceInMeters,
                Duration = TimeSpan.FromSeconds(existingResult.Duration),
                EncodedPolyline = existingResult.EncodedPolyline,
                Origin = originAddresses[0],
                Destination = destinationAddresses[0],
                IsSuccess = true
            };
        }

        return await ExecuteRouteCalculationAsync(originAddresses[0], destinationAddresses[0], cancellationToken);
    }

    public async Task<RouteCalculationAddress[]> GeocodeAsync(string address, CancellationToken cancellationToken)
    {
        NameValueCollection query = System.Web.HttpUtility.ParseQueryString(string.Empty);
        query["address"] = address;
        query["key"] = _settings.ApiKey;
        query["region"] = "br";
        query["language"] = "pt-BR";
        query["components"] = "country:BR";

        UriBuilder uriBuilder = new(_settings.GeocodeEndpoint)
        {
            Query = query.ToString()
        };

        HttpRequestMessage request = new(HttpMethod.Get, uriBuilder.ToString());

        GeocodeResponse? content = await externalRequestService.SendRequestAndReadAsAsync<GeocodeResponse>(request, cancellationToken);

        if (content == null)
        {
            return [];
        }

        if (content.Status != GeocodeStatus.OK)
        {
            return [];
        }

        List<RouteCalculationAddress> addresses = [];
        foreach (var result in content.Results)
        {
            RouteCalculationAddress addr = ParseAddress(result.AddressComponents);

            addr.Latitude = result.Geometry.Location.Latitude;
            addr.Longitude = result.Geometry.Location.Longitude;

            addresses.Add(addr);
        }
        return [.. addresses];
    }

    public async Task<RouteCalculationAddress[]> GeocodeAsync(Coordinate point, CancellationToken cancellationToken)
    {
        NameValueCollection query = System.Web.HttpUtility.ParseQueryString(string.Empty);
        query["latlng"] = $"{Math.Round(point.Latitude, 6).ToString(new CultureInfo("en-US"))},{Math.Round(point.Longitude, 6).ToString(new CultureInfo("en-US"))}";
        query["key"] = _settings.ApiKey;
        query["region"] = "br";
        query["language"] = "pt-BR";
        //query["components"] = "country:BR";

        UriBuilder uriBuilder = new(_settings.GeocodeEndpoint)
        {
            Query = query.ToString()
        };

        HttpRequestMessage request = new(HttpMethod.Get, uriBuilder.ToString());

        GeocodeResponse? content = await externalRequestService.SendRequestAndReadAsAsync<GeocodeResponse>(request, cancellationToken);

        if (content == null)
        {
            return [];
        }
        List<RouteCalculationAddress> addresses = [];
        foreach (var result in content.Results)
        {
            RouteCalculationAddress addr = ParseAddress(result.AddressComponents);

            addr.Latitude = result.Geometry.Location.Latitude;
            addr.Longitude = result.Geometry.Location.Longitude;

            addresses.Add(addr);
        }
        return [.. addresses];
    }

    private async Task<RouteCalculationResult> ExecuteRouteCalculationAsync(RouteCalculationAddress origin, RouteCalculationAddress destination, CancellationToken cancellationToken)
    {
        RouteCalculationResult routeCalculation;
        try
        {
            HttpRequestMessage request = new(HttpMethod.Post, _settings.ComputeRouteEndpoint);

            var body = new
            {
                origin = new
                {
                    location = new
                    {
                        latLng = new
                        {
                            latitude = origin.Latitude,
                            longitude = origin.Longitude,
                        }
                    }
                },
                destination = new
                {
                    location = new
                    {
                        latLng = new
                        {
                            latitude = destination.Latitude,
                            longitude = destination.Longitude,
                        }
                    }
                },
                travelMode = TravelMode.TWO_WHEELER,
                regionCode = "BR",
                languageCode = "pt-BR",
                units = "metric"
            };

            request.Content = new StringContent(JsonSerializer.Serialize(body));
            request.Headers.Add("X-Goog-FieldMask", "routes.duration,routes.distanceMeters,routes.polyline.encodedPolyline");
            request.Headers.Add("X-Goog-Api-Key", _settings.ApiKey);
            GoogleMapsRequestResult response = await externalRequestService.SendRequestAndReadAsAsync<GoogleMapsRequestResult>(request, cancellationToken)
                                               ?? throw new NotImplementedException();

            GoogleMapRequestRoute route = response.Routes![0];

            routeCalculation = new()
            {
                IsSuccess = true,
                DistanceInMeters = route.DistanceMeters,
                Duration = route.Duration != null ? TimeSpan.FromSeconds(double.Parse(route.Duration[..^1])) : null,
                EncodedPolyline = route.Polyline!.EncodedPolyline,
                Origin = origin,
                Destination = destination
            };

            RouteInfo routeInfo = new()
            {
                Origin = new Coordinate
                {
                    Latitude = origin.Latitude,
                    Longitude = origin.Longitude
                },
                Destination = new Coordinate
                {
                    Latitude = destination.Latitude,
                    Longitude = destination.Longitude
                },
                DistanceInMeters = route.DistanceMeters,
                EncodedPolyline = routeCalculation.EncodedPolyline,
                Duration = (int)(routeCalculation.Duration?.TotalSeconds ?? 0)
            };

            await dataContext.Get<RouteInfo>().AddAsync(routeInfo, cancellationToken);
            await dataContext.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            routeCalculation = new()
            {
                Duration = null,
                DistanceInMeters = null,
                EncodedPolyline = null,
                IsSuccess = false,
            };
        }
        return routeCalculation;
    }

    private async Task<RouteInfo?> FindExistingRouteCalculationAsync(RouteCalculationAddress origin, RouteCalculationAddress destination, CancellationToken cancellationToken)
    {
        return await dataContext.ExecuteProcedureAsync<RouteInfo>("GetRouteInfoWithinDistance", new Dictionary<string, object>
        {
            ["originLatitude"] = origin.Latitude,
            ["originLongitude"] = origin.Longitude,
            ["destinationLatitude"] = destination.Latitude,
            ["destinationLongitude"] = destination.Longitude,
            ["maxDistance"] = 0.050d
        }, cancellationToken);
    }

    public static RouteCalculationAddress ParseAddress(IEnumerable<AddressComponent> components)
    {
        RouteCalculationAddress formattedAddress = new()
        {
            Latitude = 0,
            Longitude = 0,
            Street = string.Empty,
            Number = string.Empty,
            Complement = string.Empty,
            District = string.Empty,
            PostalCode = string.Empty,
            City = string.Empty,
            State = string.Empty,
            Reference = string.Empty
        };

        foreach (AddressComponent component in components)
        {
            if (component.Types.Contains("route"))
            {
                formattedAddress.Street = component.LongName;
            }
            else if (component.Types.Contains("street_number"))
            {
                formattedAddress.Number = component.LongName;
            }
            else if (component.Types.Contains("subpremise"))
            {
                formattedAddress.Complement = component.LongName;
            }
            else if (component.Types.Contains("sublocality_level_1"))
            {
                formattedAddress.District = component.LongName;
            }
            else if (component.Types.Contains("postal_code"))
            {
                formattedAddress.PostalCode = component.LongName;
            }
            else if (component.Types.Contains("administrative_area_level_2"))
            {
                formattedAddress.City = component.LongName;
            }
            else if (component.Types.Contains("administrative_area_level_1"))
            {
                formattedAddress.State = component.LongName;
            }
            else if (component.Types.Contains("point_of_interest"))
            {
                formattedAddress.Reference = component.LongName;
            }
        }
        return formattedAddress;
    }
}