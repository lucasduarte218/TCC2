using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Financial;

public class ExportInvoicesToPdfUseCase(IInvoiceExporter invoiceExporter,
                                        IDataContext dataContext,
                                        IUserContextService userContextService) : IExportInvoicesToPdfUseCase
{
    public async Task<Result<byte[]>> ExecuteAsync(long invoiceId, CancellationToken cancellationToken)
    {
        UserContext? currentUser = userContextService.GetUserContext();

        if (currentUser == null)
        {
            return Result<byte[]>.Failure("User not authenticated", ResultErrorType.Unauthorized);
        }

        if (currentUser.Type == UserType.Courier)
        {
            return Result<byte[]>.Failure("Você não tem a permissão para executar essa ação", ResultErrorType.Unauthorized);
        }

        IQueryable<Invoice> invoices = dataContext.Get<Invoice>()
                                                  .Where(i => i.DeletedAt == null);

        if (currentUser.Type == UserType.Merchant)
        {
            invoices = invoices.Where(i => i.CompanyId == currentUser.CompanyId);
        }

        Invoice? invoice = await invoices.Where(i => i.InvoiceId == invoiceId)
                                         .FirstOrDefaultAsync(cancellationToken);

        if (invoice is null)
        {
            return Result<byte[]>.Failure($"Fatura com ID {invoiceId} não encontrada", ResultErrorType.NotFound);
        }

        try
        {
            byte[] content = await invoiceExporter.ExportToPdfAsync(invoiceId, cancellationToken);
            return Result<byte[]>.Success("O PDF foi gerado com sucesso", content);
        }
        catch (Exception ex)
        {
            return Result<byte[]>.Failure($"Erro ao gerar o PDF: {ex.Message}", ResultErrorType.BusinessError);
        }
    }
}