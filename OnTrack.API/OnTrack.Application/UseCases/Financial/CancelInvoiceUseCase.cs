using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Extensions;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Financial;

public class CancelInvoiceUseCase(IDataContext dataContext,
                                  IUserContextService userContextService,
                                  IFinancialService financialService) : ICancelInvoiceUseCase
{
    public async Task<Result<CancelInvoiceResultDTO>> ExecuteAsync(CancelInvoiceDTO cancelInvoiceDTO, CancellationToken cancellationToken)
    {
        // Verificar permissões do usuário
        UserContext userContext = userContextService.GetUserContext();

        if (userContext.Type is not (UserType.Root or UserType.Admin or UserType.Operator))
            return Result<CancelInvoiceResultDTO>.Failure("Usuário não autorizado a cancelar faturas", ResultErrorType.Unauthorized);

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            // Buscar invoice e verificar se existe, incluindo suas entries com status Invoiced
            Invoice? invoice = await dataContext.Get<Invoice>()
                                                .Where(i => i.InvoiceId == cancelInvoiceDTO.InvoiceId && i.DeletedAt == null)
                                                .Include(i => i.FinancialEntries.Where(fe => fe.Status == FinancialEntryStatus.Invoiced && fe.DeletedAt == null))
                                                .FirstOrDefaultAsync(cancellationToken);

            if (invoice is null)
                return Result<CancelInvoiceResultDTO>.Failure("Fatura não encontrada", ResultErrorType.NotFound);

            // Validar status da invoice (deve ser Open ou Overdue)
            if (invoice.Status is not (InvoiceStatus.Open or InvoiceStatus.Overdue))
                return Result<CancelInvoiceResultDTO>.Failure("Status inválido para cancelamento.", ResultErrorType.ValidationError);

            // Verificar se existem pagamentos registrados
            bool hasPayments = await dataContext.Get<InvoicePayment>()
                                                .AnyAsync(p => p.InvoiceId == invoice.InvoiceId && p.DeletedAt == null, cancellationToken);

            if (hasPayments)
                return Result<CancelInvoiceResultDTO>.Failure("Fatura não cancelável: pagamento já registrado.", ResultErrorType.ValidationError);

            // Armazenar o status anterior (para o retorno)
            InvoiceStatus previousStatus = invoice.Status;

            // Lista para armazenar as entries restauradas
            List<QueryFinancialEntriesResultDTO> restoredEntries = [];

            // Processar o motivo do cancelamento
            string reason = cancelInvoiceDTO.Reason.SafeTrimAndTruncateOrEmpty(120);

            // Restaurar as FinancialEntries associadas ao invoice de Invoiced para Confirmed
            foreach (FinancialEntry entry in invoice.FinancialEntries.ToList())
            {
                // Remover vínculo com a invoice
                entry.InvoiceId = null;

                // Atualizar o status para Confirmed
                Result<FinancialEntry> updateResult = await financialService.UpdateFinancialEntryStatusAsync(entry.FinancialEntryId,
                                                                                                             FinancialEntryStatus.Confirmed,
                                                                                                             cancellationToken);

                if (!updateResult.IsSuccess)
                {
                    return Result<CancelInvoiceResultDTO>.Failure($"Erro ao atualizar status do lançamento {entry.FinancialEntryId}: {updateResult.Message}", ResultErrorType.BusinessError);
                }

                // Registrar na lista de entries restauradas
                // Adiciona entrada às devoluções e atualiza as notas
                updateResult.Data!.Notes += $";ACT=CANCEL;REASON={reason};CMD=CancelInvoice";
                restoredEntries.Add(MapFinancialEntryToDTO(updateResult.Data));
            }

            // Atualizar o status da fatura para Cancelled
            invoice.Status = InvoiceStatus.Cancelled;
            invoice.UpdatedAt = DateTimeOffset.UtcNow;
            invoice.Notes = string.Join(' ', invoice.Notes, $"Fatura cancelada em {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm:ss}. Motivo: {reason ?? "Não especificado"}");

            dataContext.Get<Invoice>().Update(invoice);
            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            // Preparar o resultado
            CancelInvoiceResultDTO result = new()
            {
                InvoiceId = invoice.InvoiceId,
                PreviousStatus = previousStatus,
                CancelledAt = invoice.UpdatedAt ?? DateTimeOffset.UtcNow,
                RestoredEntries = restoredEntries,
                TotalRestoredEntries = restoredEntries.Count
            };

            return Result<CancelInvoiceResultDTO>.Success("Fatura cancelada com sucesso", result);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static QueryFinancialEntriesResultDTO MapFinancialEntryToDTO(FinancialEntry entry)
    {
        return new QueryFinancialEntriesResultDTO
        {
            FinancialEntryId = entry.FinancialEntryId,
            CompanyId = entry.CompanyId,
            OrderId = entry.OrderId,
            ContractId = entry.ContractId,
            InvoiceId = entry.InvoiceId,
            OriginInvoiceId = entry.OriginInvoiceId,
            Description = entry.Description,
            Amount = entry.Amount,
            Type = entry.Type,
            SubType = entry.SubType,
            Status = entry.Status,
            Notes = entry.Notes,
            CreatedAt = entry.CreatedAt,
            UpdatedAt = entry.UpdatedAt
        };
    }
}