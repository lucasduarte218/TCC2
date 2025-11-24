using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Services;

public class FinancialService(IDataContext dataContext) : IFinancialService
{
    public async Task<Result<FinancialEntry>> RegisterFinancialEntryAsync(FinancialEntryDTO request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            return Result<FinancialEntry>.Failure("O valor da entrada financeira deve ser positivo", ResultErrorType.ValidationError);

        try
        {
            using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

            try
            {
                FinancialEntry financialEntry = new()
                {
                    CompanyId = request.CompanyId,
                    OrderId = request.OrderId,
                    ContractId = request.ContractId,
                    InvoiceId = request.InvoiceId,
                    OriginInvoiceId = request.OriginInvoiceId,
                    Description = request.Description,
                    Amount = request.Amount,
                    Type = request.Type,
                    SubType = request.SubType,
                    Status = request.Status,
                    Notes = request.Notes
                };

                await dataContext.Get<FinancialEntry>().AddAsync(financialEntry, cancellationToken);

                // Atualizar balance somente para status que impactam o saldo
                if (ShouldUpdateBalance(request.Status))
                {
                    await MarkCompanyBalanceAsStaleAsync(request.CompanyId, cancellationToken);
                }

                await dataContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return Result<FinancialEntry>.Success("Entrada financeira registrada com sucesso", financialEntry);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result<FinancialEntry>.Failure($"Erro ao registrar entrada financeira: {ex.Message}", ResultErrorType.BusinessError);
            }
        }
        catch (Exception ex)
        {
            return Result<FinancialEntry>.Failure($"Erro ao iniciar transação financeira: {ex.Message}", ResultErrorType.BusinessError);
        }
    }

    public async Task<Result<FinancialEntry>> UpdateFinancialEntryStatusAsync(long financialEntryId, FinancialEntryStatus newStatus, CancellationToken cancellationToken = default)
    {
        try
        {
            using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

            try
            {
                FinancialEntry? entry = await dataContext.Get<FinancialEntry>()
                    .Where(fe => fe.FinancialEntryId == financialEntryId && fe.DeletedAt == null)
                    .FirstOrDefaultAsync(cancellationToken);

                if (entry is null)
                    return Result<FinancialEntry>.Failure("Entrada financeira não encontrada", ResultErrorType.NotFound);

                FinancialEntryStatus oldStatus = entry.Status;

                // Validar transição de status
                if (!IsValidStatusTransition(oldStatus, newStatus))
                    return Result<FinancialEntry>.Failure($"Transição de status inválida: {oldStatus} -> {newStatus}", ResultErrorType.ValidationError);

                // Calcular impacto no balance
                bool oldStatusImpactsBalance = ShouldUpdateBalance(oldStatus);
                bool newStatusImpactsBalance = ShouldUpdateBalance(newStatus);

                // Se mudou o impacto no balance, precisa ajustar
                if (oldStatusImpactsBalance != newStatusImpactsBalance)
                {
                    await MarkCompanyBalanceAsStaleAsync(entry.CompanyId, cancellationToken);
                }

                entry.Status = newStatus;
                dataContext.Get<FinancialEntry>().Update(entry);

                await dataContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return Result<FinancialEntry>.Success($"Status da entrada financeira atualizado de {oldStatus} para {newStatus}", entry);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result<FinancialEntry>.Failure($"Erro ao atualizar status da entrada financeira: {ex.Message}", ResultErrorType.BusinessError);
            }
        }
        catch (Exception ex)
        {
            return Result<FinancialEntry>.Failure($"Erro ao iniciar transação: {ex.Message}", ResultErrorType.BusinessError);
        }
    }

    private static bool ShouldUpdateBalance(FinancialEntryStatus status)
    {
        return status switch
        {
            FinancialEntryStatus.Confirmed => true,   // Impacta saldo, pode ser faturada
            FinancialEntryStatus.Processed => true,   // Impacta saldo, não pode ser faturada (pagamentos)
            FinancialEntryStatus.Pending => false,    // Não impacta saldo
            FinancialEntryStatus.Invoiced => false,   // Já impactou quando era Confirmed
            FinancialEntryStatus.Cancelled => false,  // Não impacta saldo            
            _ => false
        };
    }

    private static bool IsValidStatusTransition(FinancialEntryStatus from, FinancialEntryStatus to)
    {
        return from switch
        {
            FinancialEntryStatus.Pending => to is FinancialEntryStatus.Confirmed or FinancialEntryStatus.Cancelled,
            FinancialEntryStatus.Confirmed => to is FinancialEntryStatus.Invoiced or FinancialEntryStatus.Cancelled,
            FinancialEntryStatus.Invoiced => to is FinancialEntryStatus.Processed or FinancialEntryStatus.Confirmed,
            FinancialEntryStatus.Cancelled => false, // Status final            
            FinancialEntryStatus.Processed => false, // Status final
            _ => false
        };
    }

    private async Task MarkCompanyBalanceAsStaleAsync(long companyId, CancellationToken cancellationToken)
    {
        CompanyBalance? companyBalance = await dataContext.Get<CompanyBalance>()
                                                          .Where(cb => cb.CompanyId == companyId && cb.DeletedAt == null)
                                                          .FirstOrDefaultAsync(cancellationToken);

        if (companyBalance is null)
        {
            companyBalance = new CompanyBalance
            {
                CompanyId = companyId,
                AccumulatedBalance = 0,
                IsStale = true
            };
            await dataContext.Get<CompanyBalance>().AddAsync(companyBalance, cancellationToken);
        }
        else
        {
            companyBalance.IsStale = true;
            dataContext.Get<CompanyBalance>().Update(companyBalance);
        }
    }
}