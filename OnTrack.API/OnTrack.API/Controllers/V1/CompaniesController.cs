using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.Companies.Requests;
using OnTrack.API.Entities.Companies.Responses;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.UseCases.Companies;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class CompaniesController(IMapper mapper) : ApiControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithResult<CreateCompanyResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> Create([FromServices] ICreateCompanyUseCase useCase,
                                           [FromBody] CreateCompanyRequest createCompanyRequest,
                                           CancellationToken cancellationToken)
    {
        CreateCompanyDTO createCompanyDTO = mapper.Map<CreateCompanyDTO>(createCompanyRequest);

        Result<CreateCompanyResponse> result = await useCase.ExecuteAsync(createCompanyDTO, cancellationToken)
                                                            .MapResultTo(mapper.Map<CreateCompanyResponse>);

        return HandleResult(result);
    }

    [HttpPatch("{companyId}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<UpdateCompanyResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> Update([FromServices] IUpdateCompanyUseCase useCase,
                                           [FromRoute] long companyId,
                                           [FromBody] UpdateCompanyRequest updateCompanyRequest,
                                           CancellationToken cancellationToken)
    {
        UpdateCompanyDTO updateCompanyDTO = mapper.Map<UpdateCompanyDTO>(updateCompanyRequest);

        Result<UpdateCompanyResponse> result = await useCase.ExecuteAsync(companyId, updateCompanyDTO, cancellationToken)
                                                            .MapResultTo(mapper.Map<UpdateCompanyResponse>);

        return HandleResult(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiCollectionResponse<GetCompanyResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GetCompanies([FromServices] IQueryCompaniesUseCase useCase,
                                                  [FromQuery] GetCompaniesRequest getCompaniesRequest,
                                                  CancellationToken cancellationToken)
    {
        QueryCompaniesDTO queryCompaniesDTO = mapper.Map<QueryCompaniesDTO>(getCompaniesRequest);

        Result<GetItemsQueryResultDTO<GetCompanyResponse>> result = await useCase.ExecuteAsync(queryCompaniesDTO, cancellationToken)
                                                                                 .MapResultTo((GetItemsQueryResultDTO<GetCompanyResultDTO> x) => new GetItemsQueryResultDTO<GetCompanyResponse>
                                                                                 {
                                                                                     Limit = x.Limit,
                                                                                     Offset = x.Offset,
                                                                                     TotalItems = x.TotalItems,
                                                                                     Results = x.Results.Select(r => mapper.Map<GetCompanyResponse>(r)).ToList()
                                                                                 });

        return HandleResult(result);
    }

    [HttpGet("{companyId}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<GetCompanyResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [Authorize]
    public async Task<IActionResult> Get([FromServices] IGetCompanyUseCase useCase,
                                        [FromRoute] long companyId,
                                        CancellationToken cancellationToken)
    {
        Result<GetCompanyResponse> result = await useCase.ExecuteAsync(companyId, cancellationToken)
                                                         .MapResultTo(mapper.Map<GetCompanyResponse>);

        return HandleResult(result);
    }

    [HttpDelete("{companyId}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> Delete([FromServices] IDeleteCompanyUseCase useCase,
                                           [FromRoute] long companyId,
                                           CancellationToken cancellationToken)
    {
        Result result = await useCase.ExecuteAsync(companyId, cancellationToken);

        return HandleResult(result);
    }
}