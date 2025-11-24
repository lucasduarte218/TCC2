using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.Regions.Requests;
using OnTrack.API.Entities.Regions.Responses;
using OnTrack.API.Entities.Routes;
using OnTrack.API.Extensions;
using OnTrack.API.Mappers;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Regions;
using OnTrack.Application.Entities.RouteCalculation;
using OnTrack.Application.Interfaces.Mapping;
using OnTrack.Application.Interfaces.UseCases.Regions;
using OnTrack.Domain.Utils;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class MapsController(IMapService mapService, IMapper mapper) : ApiControllerBase
{
    [HttpPost("Route")]
    [ProducesResponseType(typeof(ApiResponseWithResult<RouteCalculationResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> CalculateRoute([FromBody] RouteCalculationRequest request, CancellationToken cancellationToken)
    {
        RouteCalculationResult result;

        if (request.Origin.Latitude is not null
            && request.Origin.Longitude is not null
            && request.Destination.Latitude is not null
            && request.Destination.Longitude is not null)
        {
            RouteCalculationParameters parameters = new()
            {
                Origin = new Coordinate
                {
                    Latitude = request.Origin.Latitude.Value,
                    Longitude = request.Origin.Longitude.Value,
                },
                Destination = new Coordinate()
                {
                    Latitude = request.Destination.Latitude.Value,
                    Longitude = request.Destination.Longitude.Value,
                },
                IncludeOriginAddress = request.Origin.IncludeAddress,
                IncludeDestinationAddress = request.Destination.IncludeAddress,
            };

            result = await mapService.CalculateRouteAsync(parameters, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(request.Origin.Address) && !string.IsNullOrWhiteSpace(request.Destination.Address))
        {
            result = await mapService.CalculateRouteAsync(request.Origin.Address, request.Destination.Address, cancellationToken);
        }
        else
        {
            return BadRequest(new ApiResponse
            {
                Message = "Consulta inválida. É necessário informar a origem e o destino",
                Success = false,
            });
        }

        if (result.IsSuccess)
        {
            RouteCalculationResponse response = result.ToResponse();
            return Ok("Rota calculada com sucesso", response);
        }
        return BadRequest(new ApiResponse
        {
            Message = "Não foi possível calcular a rota entre os pontos informados",
            Success = false,
        });

    }

    [HttpGet("Geocode")]
    [ProducesResponseType(typeof(ApiResponseWithResult<RouteCalculationAddress>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GeocodeAddress([FromQuery] string? address, [FromQuery] decimal? latitude, decimal? longitude, CancellationToken cancellationToken)
    {
        RouteCalculationAddress[] result;

        if (latitude is not null && longitude is not null)
        {
            Coordinate coordinate = new()
            {
                Longitude = longitude.Value,
                Latitude = latitude.Value,
            };

            result = await mapService.GeocodeAsync(coordinate, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(address))
        {
            result = await mapService.GeocodeAsync(address, cancellationToken);
        }
        else
        {
            return BadRequest(new ApiResponse
            {
                Message = "Consulta inválida",
                Success = false,
            });
        }

        return Ok("Consulta realizada com sucesso", result);
    }

    [HttpGet("regions")]
    [ProducesResponseType(typeof(ApiResponseWithResult<RegionResponse[]>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GetRegions([FromServices] IQueryRegionsUseCase useCase,
                                                CancellationToken cancellationToken)
    {
        Result<IEnumerable<RegionResponse>> result = await useCase.ExecuteAsync(cancellationToken)
                                                                  .MapResultTo(r => r.Regions.Select(mapper.Map<RegionResponse>));

        return HandleResult(result);
    }

    [HttpPost("regions")]
    [ProducesResponseType(typeof(ApiResponseWithResult<RegionManipulationResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> ManageRegions([FromServices] IRegionManipulationUseCase useCase,
                                                   [FromBody] RegionManipulationRequest request,
                                                   CancellationToken cancellationToken)
    {
        RegionManipulationDTO response = mapper.Map<RegionManipulationDTO>(request);

        Result<RegionManipulationResponse> result = await useCase.ExecuteAsync(response, cancellationToken)
                                                                 .MapResultTo(mapper.Map<RegionManipulationResponse>);

        return HandleResult(result);
    }
}