namespace OnTrack.Application.Interfaces.Financial;

public interface IInvoiceExporter
{
    Task<byte[]> ExportToPdfAsync(long invoiceId, CancellationToken cancellationToken = default);
}
