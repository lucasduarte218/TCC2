using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Services;

public class ContractBillingService(IDataContext dataContext, IFinancialService financialService) : IContractBillingService
{
    public async Task HandleOrderCreatedAsync(Order order, Contract contract, decimal customFeeAmount, CancellationToken cancellationToken)
    {
        if (contract.Status != ContractStatus.Active)
            return;

        if (!order.CompanyId.HasValue)
            return;

        if (customFeeAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(customFeeAmount), "O valor manual não pode ser negativo.");
        }

        switch (contract.BillingType)
        {
            case BillingType.PerOrder:
                await CreateFinancialEntryForOrderAsync(order, contract, customFeeAmount, cancellationToken);
                break;

            case BillingType.Fixed:
                await CreateFinancialEntryForOrderAsync(order, contract, customFeeAmount, cancellationToken);
                break;

            case BillingType.Percentage:
                await CreateFinancialEntryForOrderAsync(order, contract, customFeeAmount, cancellationToken);
                break;
        }
    }
    public async Task HandleOrderCreatedAsync(Order order, Contract contract, CancellationToken cancellationToken)
    {
        if (contract.Status != ContractStatus.Active)
            return;

        if (!order.CompanyId.HasValue)
            return;

        switch (contract.BillingType)
        {
            case BillingType.PerOrder:
                await CreateFinancialEntryForOrderAsync(order, contract, contract.FeeAmount, cancellationToken);
                break;

            case BillingType.Fixed:
                await HandlePeriodicBillingAsync(order, contract, cancellationToken);
                break;

            case BillingType.Percentage:
                await CreateFinancialEntryForOrderAsync(order, contract, contract.FeeAmount, cancellationToken);
                break;
        }
    }

    private async Task CreateFinancialEntryForOrderAsync(Order order, Contract contract, decimal amount, CancellationToken cancellationToken)
    {
        var financialEntryDTO = new FinancialEntryDTO
        {
            CompanyId = order.CompanyId!.Value,
            OrderId = order.OrderId,
            ContractId = contract.ContractId,
            Description = $"Custo do pedido {order.OrderId}",
            Amount = amount,
            Type = EntryType.Debit,
            SubType = EntrySubType.OrderCharge,
            Status = FinancialEntryStatus.Pending,
            Notes = ""
        };

        await financialService.RegisterFinancialEntryAsync(financialEntryDTO, cancellationToken);
    }

    private async Task HandlePeriodicBillingAsync(Order order, Contract contract, CancellationToken cancellationToken)
    {
        DateTimeOffset orderDate = order.CreatedAt;
        DateTimeOffset periodStart = CalculatePeriodStart(orderDate, contract);
        DateTimeOffset periodEnd = CalculatePeriodEnd(periodStart, contract);

        bool hasExistingEntry = await dataContext.Get<FinancialEntry>()
            .Where(fe => fe.ContractId == contract.ContractId &&
                        fe.CompanyId == order.CompanyId!.Value &&
                        fe.Status == FinancialEntryStatus.Confirmed &&
                        fe.CreatedAt >= periodStart &&
                        fe.CreatedAt <= periodEnd &&
                        fe.DeletedAt == null)
            .AnyAsync(cancellationToken);

        if (!hasExistingEntry)
        {
            string periodDescription = GeneratePeriodDescription(contract.BillingPeriod, periodStart, periodEnd);

            FinancialEntryDTO financialEntryDTO = new()
            {
                CompanyId = order.CompanyId!.Value,
                OrderId = null,
                ContractId = contract.ContractId,
                Description = periodDescription,
                Amount = contract.FeeAmount,
                Type = EntryType.Debit,
                SubType = EntrySubType.ContractCharge,
                Status = FinancialEntryStatus.Confirmed,
                Notes = ""
            };

            Entities.Result<FinancialEntry> result = await financialService.RegisterFinancialEntryAsync(financialEntryDTO, cancellationToken);

            if (!result.IsSuccess)
            {
                throw new InvalidOperationException(result.Message);
            }
        }
    }

    private static DateTimeOffset CalculatePeriodStart(DateTimeOffset orderDate, Contract contract)
    {
        return contract.BillingPeriod switch
        {
            BillingPeriod.Daily => orderDate.Date,
            BillingPeriod.Weekly => CalculateWeekStart(orderDate, contract.BillingAnchorWeekStart ?? DayOfWeek.Monday),
            BillingPeriod.Monthly => CalculateMonthStart(orderDate, contract.BillingAnchorDay ?? 1),
            _ => orderDate.Date
        };
    }

    private static DateTimeOffset CalculatePeriodEnd(DateTimeOffset periodStart, Contract contract)
    {
        return contract.BillingPeriod switch
        {
            BillingPeriod.Daily => periodStart.AddDays(1).AddTicks(-1),
            BillingPeriod.Weekly => periodStart.AddDays(7).AddTicks(-1),
            BillingPeriod.Monthly => periodStart.AddMonths(1).AddTicks(-1),
            _ => periodStart.AddDays(1).AddTicks(-1)
        };
    }

    private static DateTimeOffset CalculateWeekStart(DateTimeOffset date, DayOfWeek weekStartDay)
    {
        int daysFromWeekStart = ((int)date.DayOfWeek - (int)weekStartDay + 7) % 7;
        return date.Date.AddDays(-daysFromWeekStart);
    }

    private static DateTimeOffset CalculateMonthStart(DateTimeOffset date, int anchorDay)
    {
        int year = date.Year;
        int month = date.Month;

        int daysInMonth = DateTime.DaysInMonth(year, month);
        int actualAnchorDay = Math.Min(anchorDay, daysInMonth);

        if (date.Day >= actualAnchorDay)
        {
            return new DateTimeOffset(year, month, actualAnchorDay, 0, 0, 0, date.Offset);
        }
        else
        {
            if (month == 1)
            {
                year--;
                month = 12;
            }
            else
            {
                month--;
            }

            daysInMonth = DateTime.DaysInMonth(year, month);
            actualAnchorDay = Math.Min(anchorDay, daysInMonth);

            return new DateTimeOffset(year, month, actualAnchorDay, 0, 0, 0, date.Offset);
        }
    }

    private static string GeneratePeriodDescription(BillingPeriod billingPeriod, DateTimeOffset periodStart, DateTimeOffset periodEnd)
    {
        string periodType = billingPeriod switch
        {
            BillingPeriod.Daily => "diária",
            BillingPeriod.Weekly => "semanal",
            BillingPeriod.Monthly => "mensal",
            _ => "personalizada"
        };

        return $"Taxa {periodType} do contrato - Período: {periodStart:dd/MM/yyyy} a {periodEnd:dd/MM/yyyy}";
    }
}