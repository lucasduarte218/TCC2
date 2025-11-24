using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface IGetInvoiceDetailsUseCase
{
    Task<Result<GetInvoiceDetailsResultDTO>> ExecuteAsync(long invoiceId, CancellationToken cancellationToken);
}