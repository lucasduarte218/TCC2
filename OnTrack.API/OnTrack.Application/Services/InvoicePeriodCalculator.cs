using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Extensions;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Services;

public class InvoicePeriodCalculator : IInvoicePeriodCalculator
{
    public InvoicePeriod Calculate(List<FinancialEntry> financialEntries, Contract contract)
    {
        if (financialEntries == null || financialEntries.Count == 0)
            throw new ArgumentException("Não há lançamentos para calcular período da fatura");

        switch (contract.BillingType)
        {
            case BillingType.Fixed:
                {
                    DateTimeOffset referenceDate = financialEntries.Min(e => e.CreatedAt);
                    return contract.BillingPeriod switch
                    {
                        BillingPeriod.Daily => new InvoicePeriod
                        {
                            Start = new DateTimeOffset(referenceDate.Date, referenceDate.Offset),
                            End = new DateTimeOffset(referenceDate.Date, referenceDate.Offset).AddDays(1).AddTicks(-1)
                        },
                        BillingPeriod.Weekly => new InvoicePeriod
                        {
                            Start = referenceDate.StartOfWeek(contract.BillingAnchorWeekStart ?? DayOfWeek.Monday),
                            End = referenceDate.StartOfWeek(contract.BillingAnchorWeekStart ?? DayOfWeek.Monday).AddDays(7).AddTicks(-1)
                        },
                        BillingPeriod.Monthly => new InvoicePeriod
                        {
                            Start = referenceDate.GetMonthStart(contract.BillingAnchorDay ?? 1),
                            End = referenceDate.GetMonthEnd(contract.BillingAnchorDay ?? 1)
                        },
                        _ => throw new NotSupportedException("Tipo de período não suportado")
                    };
                }

            case BillingType.Percentage:
            case BillingType.PerOrder:
                {
                    return new InvoicePeriod
                    {
                        Start = financialEntries.Min(e => e.CreatedAt),
                        End = financialEntries.Max(e => e.CreatedAt)
                    };
                }
            default:
                throw new InvalidOperationException("Tipo de cobrança não suportado");
        }
    }
}
