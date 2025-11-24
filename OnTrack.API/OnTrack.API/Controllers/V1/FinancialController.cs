using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnTrack.API.Entities;
using OnTrack.API.Entities.Financial.Requests;
using OnTrack.API.Entities.Financial.Responses;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Domain.Utils;

namespace OnTrack.API.Controllers.V1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class FinancialController(IMapper mapper) : ApiControllerBase
{
    [HttpGet("entries")]
    [ProducesResponseType(typeof(ApiCollectionResponse<QueryFinancialEntriesResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GetFinancialEntries([FromServices] IQueryFinancialEntriesUseCase useCase,
                                                         [FromQuery] QueryFinancialEntriesRequest request,
                                                         CancellationToken cancellationToken)
    {
        QueryFinancialEntriesDTO queryFinancialEntriesDTO = mapper.Map<QueryFinancialEntriesDTO>(request);

        Result<GetItemsQueryResultDTO<QueryFinancialEntriesResponse>> result = await useCase.ExecuteAsync(queryFinancialEntriesDTO, cancellationToken)
                                                                                            .MapResultTo((QueryFinancialEntriesResultDTO x) => mapper.Map<QueryFinancialEntriesResponse>(x));

        return HandleResult(result);
    }

    [HttpGet("balance")]
    [ProducesResponseType(typeof(ApiCollectionResponse<QueryCompanyBalanceResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GetCompanyBalances([FromServices] IQueryCompanyBalanceUseCase useCase,
                                                        [FromQuery] QueryCompanyBalanceRequest request,
                                                        CancellationToken cancellationToken)
    {
        QueryCompanyBalanceDTO queryCompanyBalanceDTO = mapper.Map<QueryCompanyBalanceDTO>(request);

        Result<GetItemsQueryResultDTO<QueryCompanyBalanceResponse>> result = await useCase.ExecuteAsync(queryCompanyBalanceDTO, cancellationToken)
                                                                                          .MapResultTo((QueryCompanyBalanceResultDTO x) => mapper.Map<QueryCompanyBalanceResponse>(x));

        return HandleResult(result);
    }

    [HttpGet("balance/{companyId}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<QueryCompanyBalanceResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> GetCompanyBalance([FromServices] IGetCompanyBalanceUseCase useCase,
                                                       [FromRoute] long companyId,
                                                       CancellationToken cancellationToken)
    {
        Result<QueryCompanyBalanceResponse> result = await useCase.ExecuteAsync(companyId, cancellationToken)
                                                                  .MapResultTo(mapper.Map<QueryCompanyBalanceResponse>);

        return HandleResult(result);
    }

    [HttpGet("invoices")]
    [ProducesResponseType(typeof(ApiCollectionResponse<QueryInvoicesResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GetInvoices([FromServices] IQueryInvoicesUseCase useCase,
                                                 [FromQuery] QueryInvoicesRequest request,
                                                 CancellationToken cancellationToken)
    {
        QueryInvoicesDTO queryInvoicesDTO = mapper.Map<QueryInvoicesDTO>(request);

        Result<GetItemsQueryResultDTO<QueryInvoicesResponse>> result = await useCase.ExecuteAsync(queryInvoicesDTO, cancellationToken)
                                                                                   .MapResultTo((QueryInvoicesResultDTO x) => mapper.Map<QueryInvoicesResponse>(x));

        return HandleResult(result);
    }

    [HttpGet("invoices/{invoiceId}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<GetInvoiceDetailsResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> GetInvoiceDetails([FromServices] IGetInvoiceDetailsUseCase useCase,
                                                       [FromRoute] long invoiceId,
                                                       CancellationToken cancellationToken)
    {
        Result<GetInvoiceDetailsResponse> result = await useCase.ExecuteAsync(invoiceId, cancellationToken)
                                                                .MapResultTo(mapper.Map<GetInvoiceDetailsResponse>);

        return HandleResult(result);
    }

    [HttpPost("invoices")]
    [ProducesResponseType(typeof(ApiResponseWithResult<CreateInvoiceResponse>), StatusCodes.Status201Created, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> CreateInvoice([FromServices] ICreateInvoiceUseCase useCase,
                                                   [FromBody] CreateInvoiceRequest request,
                                                   CancellationToken cancellationToken)
    {
        CreateInvoiceDTO createInvoiceDTO = mapper.Map<CreateInvoiceDTO>(request);

        Result<CreateInvoiceResponse> result = await useCase.ExecuteAsync(createInvoiceDTO, cancellationToken)
                                                            .MapResultTo(mapper.Map<CreateInvoiceResponse>);

        return result.IsSuccess
            ? Created(string.Empty, result)
            : HandleResult(result);
    }

    [HttpPost("invoices/{invoiceId}/payments")]
    [ProducesResponseType(typeof(ApiResponseWithResult<CreateInvoicePaymentResponse>), StatusCodes.Status201Created, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> CreateInvoicePayment([FromServices] ICreateInvoicePaymentUseCase useCase,
                                                          [FromRoute] long invoiceId,
                                                          [FromBody] CreateInvoicePaymentRequest request,
                                                          CancellationToken cancellationToken)
    {
        CreateInvoicePaymentDTO createInvoicePaymentDTO = mapper.Map<CreateInvoicePaymentDTO>(request);
        createInvoicePaymentDTO.InvoiceId = invoiceId; // Sobrescrever com o ID da rota

        Result<CreateInvoicePaymentResponse> result = await useCase.ExecuteAsync(createInvoicePaymentDTO, cancellationToken)
                                                                   .MapResultTo(mapper.Map<CreateInvoicePaymentResponse>);

        return result.IsSuccess
            ? Created(string.Empty, result)
            : HandleResult(result);
    }

    [HttpPost("entries/manual")]
    [ProducesResponseType(typeof(ApiResponseWithResult<CreateManualFinancialEntryResponse>), StatusCodes.Status201Created, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden, ResponseContentType.Json)]
    public async Task<IActionResult> CreateManualFinancialEntry([FromServices] ICreateManualFinancialEntryUseCase useCase,
                                                               [FromBody] CreateManualFinancialEntryRequest request,
                                                               CancellationToken cancellationToken)
    {
        CreateManualFinancialEntryDTO createManualFinancialEntryDTO = mapper.Map<CreateManualFinancialEntryDTO>(request);

        Result<CreateManualFinancialEntryResponse> result = await useCase.ExecuteAsync(createManualFinancialEntryDTO, cancellationToken)
                                                                         .MapResultTo(mapper.Map<CreateManualFinancialEntryResponse>);

        return result.IsSuccess
            ? Created(string.Empty, result)
            : HandleResult(result);
    }

    [HttpPost("invoices/{invoiceId}/cancel")]
    [ProducesResponseType(typeof(ApiResponseWithResult<CancelInvoiceResponse>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> CancelInvoice([FromServices] ICancelInvoiceUseCase useCase,
                                                   [FromRoute] long invoiceId,
                                                   [FromBody] CancelInvoiceRequest request,
                                                   CancellationToken cancellationToken)
    {
        CancelInvoiceDTO cancelInvoiceDTO = new()
        {
            InvoiceId = invoiceId,
            Reason = request.Reason
        };

        Result<CancelInvoiceResponse> result = await useCase.ExecuteAsync(cancelInvoiceDTO, cancellationToken)
                                                            .MapResultTo(mapper.Map<CancelInvoiceResponse>);

        return HandleResult(result);
    }

    [HttpPost("invoices/{invoiceId}/export")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK, ResponseContentType.Pdf)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> ExportInvoicesToPdf([FromServices] IExportInvoicesToPdfUseCase useCase,
                                                         [FromRoute] long invoiceId,
                                                         CancellationToken cancellationToken)
    {
        Result<byte[]> result = await useCase.ExecuteAsync(invoiceId, cancellationToken);
        if (result.IsSuccess)
        {
            return File(result.Data!, ResponseContentType.Pdf, $"invoice_{invoiceId}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf");
        }
        return HandleResult(result);
    }
}