using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.DeliveryWindows.Requests;
using OnTrack.API.Entities.DeliveryWindows.Responses;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class DeliveryWindowsController(IMapper mapper) : ApiControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> Create([FromServices] ICreateDeliveryWindowUseCase useCase,
                                            [FromBody] CreateDeliveryWindowsRequest deliveryWindowCreateModel,
                                            CancellationToken cancellationToken)
    {
        CreateDeliveryWindowDTO createDeliveryWindowDTO = mapper.Map<CreateDeliveryWindowDTO>(deliveryWindowCreateModel);

        Result<CreateDeliveryWindowResponse> result = await useCase.ExecuteAsync(createDeliveryWindowDTO, cancellationToken)
                                                                   .MapResultTo(mapper.Map<CreateDeliveryWindowResponse>);

        return HandleResult(result);
    }

    [HttpPatch("{deliveryWindowId}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<UpdateDeliveryWindowsResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> UpdateAsync([FromServices] IUpdateDeliveryWindowUseCase useCase,
                                                 [FromRoute] long deliveryWindowId,
                                                 [FromBody] UpdateDeliveryWindowRequest updateRequest,
                                                 CancellationToken cancellationToken)
    {
        UpdateDeliveryWindowDTO updateDeliveryWindowDTO = mapper.Map<UpdateDeliveryWindowDTO>(updateRequest);

        updateDeliveryWindowDTO.DeliveryWindowId = deliveryWindowId;

        Result<UpdateDeliveryWindowsResponse> result = await useCase.ExecuteAsync(updateDeliveryWindowDTO, cancellationToken)
                                                                    .MapResultTo(mapper.Map<UpdateDeliveryWindowsResponse>);

        return HandleResult(result);
    }

    [HttpDelete("{deliveryWindowId:long}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> DeleteAsync([FromServices] IDeleteDeliveryWindowUseCase useCase,
                                                 [FromRoute] long deliveryWindowId,
                                                 CancellationToken cancellationToken)
    {
        Result result = await useCase.ExecuteAsync(deliveryWindowId, cancellationToken);

        return HandleResult(result);
    }

    [HttpGet("{deliveryWindowId:long}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<GetDeliveryWindowResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> GetDetails([FromServices] IGetDeliveryWindowUseCase useCase,
                                                [FromRoute] long deliveryWindowId,
                                                CancellationToken cancellationToken)
    {
        Result<GetDeliveryWindowResponse> result = await useCase.ExecuteAsync(deliveryWindowId, cancellationToken)
                                                                .MapResultTo(mapper.Map<GetDeliveryWindowResponse>);

        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiCollectionResponse<QueryDeliveryWindowsResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> ListAsync([FromServices] IQueryDeliveryWindowUseCase useCase,
                                               [FromQuery] QueryDeliveryWindowsRequest request,
                                               CancellationToken cancellationToken)
    {
        QueryDeliveryWindowsDTO queryDeliveryWindowsDTO = mapper.Map<QueryDeliveryWindowsDTO>(request);

        Result<GetItemsQueryResultDTO<QueryDeliveryWindowsResponse>> result = await useCase.ExecuteAsync(queryDeliveryWindowsDTO, cancellationToken)
                                                                                           .MapResultTo((QueryDeliveryWindowsResultDTO x) => mapper.Map<QueryDeliveryWindowsResponse>(x));

        return HandleResult(result);
    }

    [HttpGet("active")]
    [ProducesResponseType(typeof(ApiResponseWithResult<GetDeliveryWindowResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> GetActiveAsync([FromServices] IGetActiveDeliveryWindowUseCase useCase,
                                                    [FromQuery] GetActiveDeliveryWindowRequest request,
                                                    CancellationToken cancellationToken)
    {
        Result<GetDeliveryWindowResponse> result = await useCase.ExecuteAsync(request.CourierUsername, cancellationToken)
                                                                .MapResultTo(mapper.Map<GetDeliveryWindowResponse>);

        return HandleResult(result);
    }


    [HttpPost("{deliveryWindowId}/start")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> StartAsync([FromServices] IStartDeliveryWindowUseCase startDeliveryWindowUseCase,
                                                [FromRoute] long deliveryWindowId,
                                                CancellationToken cancellationToken)
    {
        Result result = await startDeliveryWindowUseCase.ExecuteAsync(deliveryWindowId, cancellationToken);

        return HandleResult(result);
    }
}
