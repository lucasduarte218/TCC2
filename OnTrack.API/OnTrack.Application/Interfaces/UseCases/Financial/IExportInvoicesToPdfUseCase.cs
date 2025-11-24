using OnTrack.Application.Entities;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface IExportInvoicesToPdfUseCase
{
    Task<Result<byte[]>> ExecuteAsync(long invoiceId, CancellationToken cancellationToken);
}