using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using QuestPDF.Fluent;


namespace OnTrack.Infrastructure.Exporting.PDF;

public class PdfInvoiceExporter(IDataContext dataContext) : IInvoiceExporter
{
    public async Task<byte[]> ExportToPdfAsync(long invoiceId, CancellationToken cancellationToken = default)
    {
        try
        {
            Invoice invoice = await dataContext.Get<Invoice>()
                                                .AsNoTracking()
                                                .FirstAsync(i => i.InvoiceId == invoiceId, cancellationToken);


            List<FinancialEntry> entries = await dataContext.Get<FinancialEntry>()
                                                            .AsNoTracking()
                                                            .Where(fe => fe.InvoiceId == invoiceId)
                                                            .ToListAsync(cancellationToken);

            List<FinancialEntry> relatedEntries = await dataContext.Get<FinancialEntry>()
                                                                   .AsNoTracking()
                                                                   .Where(fe => fe.OriginInvoiceId == invoiceId)
                                                                   .ToListAsync(cancellationToken);

            List<InvoicePayment> invoicePayments = await dataContext.Get<InvoicePayment>()
                                                                    .AsNoTracking()
                                                                    .Where(ip => ip.InvoiceId == invoiceId)
                                                                    .ToListAsync(cancellationToken);

            Company company = await dataContext.Get<Company>()
                                               .AsNoTracking()
                                               .FirstAsync(c => c.CompanyId == invoice.CompanyId, cancellationToken);

            InvoicePdfModel model = new(invoice, entries, relatedEntries, invoicePayments, company);

            InvoicePdf doc = new(model);
            byte[] bytes = doc.GeneratePdf();
            //await doc.ShowInCompanionAsync(12500, cancellationToken);            
            return bytes;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to export invoice to PDF", ex);
        }
    }
}