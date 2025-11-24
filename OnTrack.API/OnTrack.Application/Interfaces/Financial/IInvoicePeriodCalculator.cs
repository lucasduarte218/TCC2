using OnTrack.Application.Entities.Financial;
using OnTrack.Domain.Entities;

namespace OnTrack.Application.Interfaces.Financial;

public interface IInvoicePeriodCalculator
{
    InvoicePeriod Calculate(List<FinancialEntry> financialEntries, Contract contract);
}