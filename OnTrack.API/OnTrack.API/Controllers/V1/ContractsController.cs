using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.Contracts;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.UseCases.Contracts;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class ContractsController(IMapper mapper) : ApiControllerBase
{
    [HttpGet("GetActiveContract/{companyId:long}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<GetContractResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> GetActiveContract([FromServices] IGetActiveContractUseCase useCase,
                                                       [FromRoute] long companyId, 
                                                       CancellationToken cancellationToken)
    {
        Result<GetContractResponse> result = await useCase.ExecuteAsync(companyId, cancellationToken)
                                                          .MapResultTo(mapper.Map<GetContractResponse>);

        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiCollectionResponse<GetContractResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GetContracts([FromServices] IQueryContractsUseCase useCase,
                                                  [FromQuery] GetContractsRequest getContractsRequest, 
                                                  CancellationToken cancellationToken)
    {
        QueryContractsDTO queryContractsDTO = mapper.Map<QueryContractsDTO>(getContractsRequest);

        Result<GetItemsQueryResultDTO<GetContractResponse>> result = await useCase.ExecuteAsync(queryContractsDTO, cancellationToken)
                                                                                 .MapResultTo((GetItemsQueryResultDTO<GetContractResultDTO> x) => new GetItemsQueryResultDTO<GetContractResponse>
                                                                                 {
                                                                                     Limit = x.Limit,
                                                                                     Offset = x.Offset,
                                                                                     TotalItems = x.TotalItems,
                                                                                     Results = x.Results.Select(r => mapper.Map<GetContractResponse>(r)).ToList()
                                                                                 });

        return HandleResult(result);
    }
}