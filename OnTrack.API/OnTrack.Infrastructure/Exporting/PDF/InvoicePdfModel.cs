using OnTrack.Domain.Entities;

namespace OnTrack.Infrastructure.Exporting.PDF;

public record InvoicePdfModel(Invoice Invoice,
                              List<FinancialEntry> Entries,
                              List<FinancialEntry> RelatedEntries,
                              List<InvoicePayment> InvoicePayments,
                              Company Company);                     

