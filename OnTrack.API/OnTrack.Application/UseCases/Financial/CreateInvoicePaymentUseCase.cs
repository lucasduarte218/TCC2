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

public class CreateInvoicePaymentUseCase(IDataContext dataContext,
                                        IUserContextService userContextService,
                                        IFinancialService financialService) : ICreateInvoicePaymentUseCase
{
    private const decimal ConciliationTolerance = 0.0001m;

    public async Task<Result<CreateInvoicePaymentResultDTO>> ExecuteAsync(CreateInvoicePaymentDTO createInvoicePaymentDTO, CancellationToken cancellationToken)
    {
        // Validações básicas
        if (createInvoicePaymentDTO.Amount <= 0)
            return Result<CreateInvoicePaymentResultDTO>.Failure("O valor do pagamento deve ser maior que zero", ResultErrorType.ValidationError);

        if (createInvoicePaymentDTO.AdditionalFee < 0)
            return Result<CreateInvoicePaymentResultDTO>.Failure("A taxa adicional não pode ser negativa", ResultErrorType.ValidationError);

        // Verificar permissões do usuário
        UserContext userContext = userContextService.GetUserContext();

        if (userContext.Type is not (UserType.Root or UserType.Admin or UserType.Operator))
            return Result<CreateInvoicePaymentResultDTO>.Failure("Usuário não autorizado a registrar pagamentos", ResultErrorType.Unauthorized);

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            // Buscar invoice e verificar se existe
            Invoice? invoice = await dataContext.Get<Invoice>()
                                                .Where(i => i.InvoiceId == createInvoicePaymentDTO.InvoiceId && i.DeletedAt == null)
                                                .FirstOrDefaultAsync(cancellationToken);

            if (invoice is null)
                return Result<CreateInvoicePaymentResultDTO>.Failure("Fatura não encontrada", ResultErrorType.NotFound);

            // Validar status da invoice (deve ser Open ou Overdue)
            if (invoice.Status is not (InvoiceStatus.Open or InvoiceStatus.Overdue))
                return Result<CreateInvoicePaymentResultDTO>.Failure("Não é possível pagar uma fatura que não está aberta ou vencida", ResultErrorType.ValidationError);

            // Verificar idempotência (se informado TransactionReference)
            if (!string.IsNullOrEmpty(createInvoicePaymentDTO.TransactionReference))
            {
                bool existingPayment = await dataContext.Get<InvoicePayment>()
                                                        .AnyAsync(p => p.InvoiceId == createInvoicePaymentDTO.InvoiceId &&
                                                            p.TransactionReference == createInvoicePaymentDTO.TransactionReference &&
                                                            p.DeletedAt == null,
                                                            cancellationToken);

                if (existingPayment)
                    return Result<CreateInvoicePaymentResultDTO>.Failure("Já existe um pagamento registrado com esta referência de transação", ResultErrorType.ValidationError);
            }

            // Buscar as linhas da fatura (entries com InvoiceId)
            var invoiceLines = await dataContext.Get<FinancialEntry>()
                .Where(fe => fe.InvoiceId == invoice.InvoiceId && 
                           fe.Status == FinancialEntryStatus.Invoiced && 
                           fe.DeletedAt == null)
                .ToListAsync(cancellationToken);

            // Calcular quanto já foi pago da fatura pelo ledger
            decimal alreadySettled = await dataContext.Get<FinancialEntry>()
                                                      .Where(fe => fe.OriginInvoiceId == invoice.InvoiceId &&
                                                                   fe.Type == EntryType.Credit &&
                                                                   fe.SubType == EntrySubType.InvoicePayment &&
                                                                   fe.Status == FinancialEntryStatus.Processed &&
                                                                   fe.DeletedAt == null)
                                                      .SumAsync(fe => fe.Amount, cancellationToken);

            // Calcular valor restante a pagar
            decimal remaining = Math.Max(0, invoice.TotalAmount - alreadySettled);

            // Se não há valor restante, rejeitar o pagamento
            if (remaining == 0)
                return Result<CreateInvoicePaymentResultDTO>.Failure("Fatura já quitada", ResultErrorType.ValidationError);

            // Calcular partições do pagamento
            decimal amountToSettle = Math.Min(createInvoicePaymentDTO.Amount, remaining);
            decimal overpayment = Math.Max(0, createInvoicePaymentDTO.Amount - remaining);
            decimal outstanding = invoice.TotalAmount - (alreadySettled + amountToSettle);

            // Rejeitar se não houver valor a processar
            if (amountToSettle == 0 && overpayment == 0)
                return Result<CreateInvoicePaymentResultDTO>.Failure("Valor de pagamento inválido", ResultErrorType.ValidationError);

            // Verificar se é pagamento completo (com tolerância mais precisa)
            bool isFullPayment = Math.Abs(outstanding) < ConciliationTolerance;
            bool isOverpayment = overpayment > 0;

            // Taxa adicional somente se for efetivamente aplicada
            decimal? additionalFee = (outstanding > 0 && createInvoicePaymentDTO.AdditionalFee > 0)
                ? createInvoicePaymentDTO.AdditionalFee
                : null;

            // Gerar mensagens padrão
            string defaultComments = $"Pagamento registrado em {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm:ss}";
            string comments = createInvoicePaymentDTO.Comments ?? defaultComments;
            string transactionReference = createInvoicePaymentDTO.TransactionReference ?? "";

            // Criar InvoicePayment
            InvoicePayment invoicePayment = new()
            {
                InvoiceId = invoice.InvoiceId,
                Amount = createInvoicePaymentDTO.Amount,
                Method = createInvoicePaymentDTO.Method,
                Status = PaymentStatus.Confirmed, // Inicialmente confirmado conforme requisito
                PaymentDate = createInvoicePaymentDTO.PaymentDate ?? DateTimeOffset.UtcNow,
                ConfirmedAt = DateTimeOffset.UtcNow,
                TransactionReference = transactionReference.SafeTrimAndTruncateOrEmpty(800),
                Comments = comments.SafeTrimAndTruncateOrEmpty(2000)
            };

            await dataContext.Get<InvoicePayment>().AddAsync(invoicePayment, cancellationToken);
            await dataContext.SaveChangesAsync(cancellationToken);

            // Lista para armazenar as entries geradas
            List<QueryFinancialEntriesResultDTO> generatedEntries = [];
            decimal totalCreditsGenerated = 0;

            // 1. Registrar entry para o pagamento principal (sempre)
            FinancialEntryDTO paymentEntry = new()
            {
                CompanyId = invoice.CompanyId,
                ContractId = invoice.ContractId,
                InvoiceId = null, // Pagamentos não pertencem a nenhuma fatura
                OriginInvoiceId = invoice.InvoiceId, // Origem é a fatura que está sendo paga
                Description = $"Pagamento da fatura #{invoice.InvoiceId}",
                Amount = amountToSettle,
                Type = EntryType.Credit, // Crédito (reduz o saldo devedor)
                SubType = EntrySubType.InvoicePayment,
                Status = FinancialEntryStatus.Processed, // Status terminal
                Notes = $"INV={invoice.InvoiceId};PAY={invoicePayment.InvoicePaymentId};TX={invoicePayment.TransactionReference}"
            };

            Result<FinancialEntry> paymentEntryResult = await financialService.RegisterFinancialEntryAsync(paymentEntry, cancellationToken);

            if (!paymentEntryResult.IsSuccess)
                return Result<CreateInvoicePaymentResultDTO>.Failure($"Erro ao registrar entry de pagamento: {paymentEntryResult.Message}", ResultErrorType.BusinessError);

            // Adicionar à lista de entries geradas
            if (paymentEntryResult.Data != null)
            {
                generatedEntries.Add(MapFinancialEntryToDTO(paymentEntryResult.Data));
                totalCreditsGenerated += amountToSettle;
            }

            // 2. Registrar entry para pagamento em excesso (overpayment)
            if (isOverpayment)
            {
                FinancialEntryDTO overpaymentEntry = new()
                {
                    CompanyId = invoice.CompanyId,
                    ContractId = invoice.ContractId,
                    InvoiceId = null, // Créditos não pertencem a nenhuma fatura
                    OriginInvoiceId = invoice.InvoiceId, // Origem é a fatura que gerou o crédito
                    Description = $"Crédito por pagamento em excesso da fatura #{invoice.InvoiceId}",
                    Amount = overpayment,
                    Type = EntryType.Credit, // Crédito (reduz o saldo devedor ou gera crédito)
                    SubType = EntrySubType.Overpayment,
                    Status = FinancialEntryStatus.Confirmed, // Confirmado para uso futuro
                    Notes = $"INV={invoice.InvoiceId};PAY={invoicePayment.InvoicePaymentId};TX={invoicePayment.TransactionReference}"
                };

                Result<FinancialEntry> overpaymentEntryResult = await financialService.RegisterFinancialEntryAsync(overpaymentEntry, cancellationToken);

                if (!overpaymentEntryResult.IsSuccess)
                    return Result<CreateInvoicePaymentResultDTO>.Failure($"Erro ao registrar entry de pagamento em excesso: {overpaymentEntryResult.Message}", ResultErrorType.BusinessError);

                // Adicionar à lista de entries geradas
                if (overpaymentEntryResult.Data != null)
                {
                    generatedEntries.Add(MapFinancialEntryToDTO(overpaymentEntryResult.Data));
                    totalCreditsGenerated += overpayment;
                }
            }

            // 3. Registrar entry para saldo remanescente (se pagamento parcial)
            if (outstanding > 0)
            {
                FinancialEntryDTO outstandingEntry = new()
                {
                    CompanyId = invoice.CompanyId,
                    ContractId = invoice.ContractId,
                    InvoiceId = null, // Saldos pendentes não pertencem a nenhuma fatura
                    OriginInvoiceId = invoice.InvoiceId, // Origem é a fatura que gerou o saldo
                    Description = $"Saldo pendente da fatura #{invoice.InvoiceId} após pagamento parcial",
                    Amount = outstanding,
                    Type = EntryType.Debit, // Débito (mantém parte do saldo devedor)
                    SubType = EntrySubType.OutstandingBalance,
                    Status = FinancialEntryStatus.Confirmed, // Confirmado para entrar no próximo ciclo
                    Notes = $"INV={invoice.InvoiceId};PAY={invoicePayment.InvoicePaymentId};TX={invoicePayment.TransactionReference}"
                };

                Result<FinancialEntry> outstandingEntryResult = await financialService.RegisterFinancialEntryAsync(outstandingEntry, cancellationToken);

                if (!outstandingEntryResult.IsSuccess)
                    return Result<CreateInvoicePaymentResultDTO>.Failure($"Erro ao registrar entry de saldo remanescente: {outstandingEntryResult.Message}", ResultErrorType.BusinessError);

                // Adicionar à lista de entries geradas
                if (outstandingEntryResult.Data != null)
                {
                    generatedEntries.Add(MapFinancialEntryToDTO(outstandingEntryResult.Data));
                }

                // 4. Registrar entry para taxas adicionais (se houver e for pagamento parcial)
                if (additionalFee.HasValue && additionalFee.Value > 0)
                {
                    string feeDescription = $"Taxa de pagamento parcial da fatura #{invoice.InvoiceId}";
                    if (!string.IsNullOrEmpty(createInvoicePaymentDTO.AdditionalFeeDescription))
                    {
                        feeDescription += $": {createInvoicePaymentDTO.AdditionalFeeDescription.SafeTrimAndTruncateOrEmpty(200)}";
                    }

                    FinancialEntryDTO feesEntry = new()
                    {
                        CompanyId = invoice.CompanyId,
                        ContractId = invoice.ContractId,
                        InvoiceId = null, // Taxas não pertencem a nenhuma fatura
                        OriginInvoiceId = invoice.InvoiceId, // Origem é a fatura que gerou a taxa
                        Description = feeDescription,
                        Amount = additionalFee.Value,
                        Type = EntryType.Debit, // Débito (aumenta o saldo devedor)
                        SubType = EntrySubType.Fees,
                        Status = FinancialEntryStatus.Confirmed, // Confirmado para entrar no próximo ciclo
                        Notes = $"INV={invoice.InvoiceId};PAY={invoicePayment.InvoicePaymentId};TX={invoicePayment.TransactionReference}"
                    };

                    Result<FinancialEntry> feesEntryResult = await financialService.RegisterFinancialEntryAsync(feesEntry, cancellationToken);

                    if (!feesEntryResult.IsSuccess)
                        return Result<CreateInvoicePaymentResultDTO>.Failure($"Erro ao registrar entry de taxas adicionais: {feesEntryResult.Message}", ResultErrorType.BusinessError);

                    // Adicionar à lista de entries geradas
                    if (feesEntryResult.Data != null)
                    {
                        generatedEntries.Add(MapFinancialEntryToDTO(feesEntryResult.Data));
                    }
                }
            }

            // Validar conciliação forte: soma dos créditos gerados deve igualar ao valor do pagamento
            if (Math.Abs(totalCreditsGenerated - createInvoicePaymentDTO.Amount) > ConciliationTolerance)
            {
                throw new Exception($"Erro de conciliação: a soma dos créditos gerados ({totalCreditsGenerated}) não corresponde ao valor do pagamento ({createInvoicePaymentDTO.Amount})");
            }

            // 5. Atualizar o status de todas as entries da fatura para Processed
            foreach (FinancialEntry entry in invoiceLines)
            {
                Result<FinancialEntry> updateResult = await financialService.UpdateFinancialEntryStatusAsync(
                    entry.FinancialEntryId, FinancialEntryStatus.Processed, cancellationToken);

                if (!updateResult.IsSuccess)
                    throw new Exception($"Erro ao atualizar status da entry {entry.FinancialEntryId}: {updateResult.Message}");
            }

            // 6. Atualizar o status da fatura para Paid
            invoice.Status = InvoiceStatus.Paid;            
            dataContext.Get<Invoice>().Update(invoice);

            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            // Preparar o resultado
            CreateInvoicePaymentResultDTO result = new()
            {
                InvoicePaymentId = invoicePayment.InvoicePaymentId,
                InvoiceId = invoicePayment.InvoiceId,
                Amount = invoicePayment.Amount,
                Method = invoicePayment.Method,
                Status = invoicePayment.Status,
                PaymentDate = invoicePayment.PaymentDate,
                ConfirmedAt = invoicePayment.ConfirmedAt,
                TransactionReference = invoicePayment.TransactionReference,
                Comments = invoicePayment.Comments,
                CreatedAt = invoicePayment.CreatedAt,

                // Informações do processamento
                InvoiceTotalAmount = invoice.TotalAmount,
                RemainingAmount = outstanding,
                IsFullPayment = isFullPayment,
                IsOverpayment = isOverpayment,
                OverpaymentAmount = isOverpayment ? overpayment : null,
                AdditionalFeeApplied = additionalFee,

                // Entradas financeiras geradas
                GeneratedEntries = generatedEntries,
                TotalEntriesGenerated = generatedEntries.Count
            };

            return Result<CreateInvoicePaymentResultDTO>.Success("Pagamento registrado com sucesso", result);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<CreateInvoicePaymentResultDTO>.Failure($"Erro ao processar pagamento: {ex.Message}", ResultErrorType.BusinessError);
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