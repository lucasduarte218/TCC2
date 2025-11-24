using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface ICancelInvoiceUseCase
{
    Task<Result<CancelInvoiceResultDTO>> ExecuteAsync(CancelInvoiceDTO cancelInvoiceDTO, CancellationToken cancellationToken);
}