using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.Orders.Requests;
using OnTrack.API.Entities.Orders.Responses;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.UseCases.Orders;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class OrdersController(IMapper mapper) : ApiControllerBase
{
    [HttpPost("standard")]
    [ProducesResponseType(typeof(ApiResponseWithResult<CreateStandardOrderResponse>), StatusCodes.Status201Created, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> CreateStandard([FromServices] ICreateOrderUseCase useCase,
                                                    [FromBody] CreateStandardOrderRequest request,
                                                    CancellationToken cancellationToken)
    {
        CreateStandardOrderDTO dto = mapper.Map<CreateStandardOrderDTO>(request);

        Result<CreateStandardOrderResponse> result = await useCase.ExecuteAsync(dto, cancellationToken)
                                                                  .MapResultTo(mapper.Map<CreateStandardOrderResponse>);

        return HandleResult(result);
    }

    [HttpGet("{orderId:long}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<GetOrderResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> Get([FromServices] IGetOrderUseCase useCase,
                                         [FromRoute] long orderId,
                                         CancellationToken cancellationToken)
    {
        Result<GetOrderResponse> result = await useCase.ExecuteAsync(orderId, cancellationToken)
                                                       .MapResultTo(mapper.Map<GetOrderResponse>);

        return HandleResult(result);
    }

    [HttpDelete("{orderId:long}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> Delete([FromServices] IDeleteOrderUseCase useCase,
                                            [FromRoute] long orderId,
                                            CancellationToken cancellationToken)
    {
        Result result = await useCase.ExecuteAsync(orderId, cancellationToken);

        return HandleResult(result);
    }

    [HttpPost("{orderId:long}/cancel")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> Cancel([FromServices] ICancelOrderUseCase useCase,
                                            [FromRoute] long orderId,
                                            CancellationToken cancellationToken)
    {
        Result result = await useCase.ExecuteAsync(orderId, cancellationToken);

        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiCollectionResponse<GetOrderResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GetOrders([FromServices] IQueryOrdersUseCase useCase,
                                               [FromQuery] GetOrdersRequest getOrdersRequest,
                                               CancellationToken cancellationToken)
    {
        QueryOrdersDTO queryOrdersDTO = mapper.Map<QueryOrdersDTO>(getOrdersRequest);

        Result<GetItemsQueryResultDTO<GetOrderResponse>> result = await useCase.ExecuteAsync(queryOrdersDTO, cancellationToken)
                                                                               .MapResultTo((GetOrderResultDTO x) => mapper.Map<GetOrderResponse>(x));

        return HandleResult(result);
    }
}