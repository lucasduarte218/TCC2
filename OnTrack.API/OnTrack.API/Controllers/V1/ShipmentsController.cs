using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.Shipments.Requests;
using OnTrack.API.Entities.Shipments.Responses;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Interfaces.UseCases.Shipments;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class ShipmentsController(IMapper mapper) : ApiControllerBase
{
    [HttpPost("{orderId}/start")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> StartShipmentAsync([FromServices] IStartShipmentUseCase useCase,
                                                        [FromRoute] long orderId,
                                                        [FromBody] StartShipmentRequest request,
                                                        CancellationToken cancellationToken)
    {
        Result result = await useCase.ExecuteAsync(orderId, request.ShipmentType, cancellationToken);

        return HandleResult(result);
    }

    [HttpPost("{orderId}/complete")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> CompleteShipmentAsync([FromServices] ICompleteShipmentUseCase useCase,
                                                           [FromRoute] long orderId,
                                                           [FromBody] DeliverShipmentRequest request,
                                                           CancellationToken cancellationToken)
    {
        var result = await useCase.ExecuteAsync(orderId, request.ShipmentType, request.Comments, cancellationToken)
                                  .MapResultTo(x => new
                                  {
                                      status = x,
                                  });

        return HandleResult(result);
    }

    [HttpGet("available-assignments")]
    [ProducesResponseType(typeof(GetAvailableAssignmentsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAvailableAssignments([FromServices] IGetAvailableAssigmentsUseCase useCase, CancellationToken cancellationToken = default)
    {
        Result<GetAvailableAssignmentsResponse> result = await useCase.ExecuteAsync(cancellationToken)
                                                                      .MapResultTo(mapper.Map<GetAvailableAssignmentsResponse>);

        return HandleResult(result);
    }

    [HttpPost("assign")]
    [ProducesResponseType(typeof(ApiResponseWithResult<AssignShipmentsResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> AssignShipmentsAsync([FromServices] IAssignShipmentsUseCase useCase,
                                                       [FromBody] List<AssignShipmentsRequest> request,
                                                       CancellationToken cancellationToken)
    {
        List<AssignShipmentsDTO> dto = mapper.Map<List<AssignShipmentsDTO>>(request);

        Result<AssignShipmentsResponse> result = await useCase.ExecuteAsync(dto, cancellationToken)
                                                              .MapResultTo(mapper.Map<AssignShipmentsResponse>);

        return HandleResult(result);
    }
}