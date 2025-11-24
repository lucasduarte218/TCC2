using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;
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

public class CreateInvoiceUseCase(IDataContext dataContext, IUserContextService userContextService, IInvoicePeriodCalculator periodCalculator) : ICreateInvoiceUseCase
{
    public async Task<Result<CreateInvoiceResultDTO>> ExecuteAsync(CreateInvoiceDTO createInvoiceDTO, CancellationToken cancellationToken)
    {
        // Validações básicas
        if (createInvoiceDTO.FinancialEntryIds.Count == 0)
            return Result<CreateInvoiceResultDTO>.Failure("Deve ser informado pelo menos uma entrada financeira", ResultErrorType.ValidationError);

        if (createInvoiceDTO.DueDate <= DateTimeOffset.UtcNow)
            return Result<CreateInvoiceResultDTO>.Failure("A data de vencimento deve ser futura", ResultErrorType.ValidationError);

        UserContext userContext = userContextService.GetUserContext();

        // Verificar permissões
        if (userContext.Type == UserType.Merchant && userContext.CompanyId != createInvoiceDTO.CompanyId)
            return Result<CreateInvoiceResultDTO>.Failure("Usuário não autorizado a criar fatura para outra empresa", ResultErrorType.Unauthorized);

        if (userContext.Type == UserType.Courier)
            return Result<CreateInvoiceResultDTO>.Failure("Usuário courier não tem permissão para criar faturas", ResultErrorType.Unauthorized);

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            // Verificar se a empresa existe
            Company? company = await dataContext.Get<Company>()
                                                .Where(c => c.CompanyId == createInvoiceDTO.CompanyId && c.DeletedAt == null)
                                                .FirstOrDefaultAsync(cancellationToken);

            if (company is null)
                return Result<CreateInvoiceResultDTO>.Failure("Empresa não encontrada", ResultErrorType.NotFound);

            // Verificar se o contrato existe e pertence à empresa
            Contract? contract = await dataContext.Get<Contract>()
                                                  .Where(c => c.ContractId == createInvoiceDTO.ContractId &&
                                                              c.CompanyId == createInvoiceDTO.CompanyId &&
                                                              c.DeletedAt == null)
                                                  .FirstOrDefaultAsync(cancellationToken);

            if (contract is null)
                return Result<CreateInvoiceResultDTO>.Failure("Contrato não encontrado ou não pertence à empresa informada", ResultErrorType.NotFound);

            // Buscar e validar as entradas financeiras
            List<FinancialEntry> financialEntries = await dataContext.Get<FinancialEntry>()
                                                                      .Where(fe => createInvoiceDTO.FinancialEntryIds.Contains(fe.FinancialEntryId) &&
                                                                                    fe.CompanyId == createInvoiceDTO.CompanyId &&
                                                                                    fe.Status == FinancialEntryStatus.Confirmed && // Apenas entries confirmadas
                                                                                    fe.InvoiceId == null && // Não deve estar associada a outro invoice
                                                                                    fe.DeletedAt == null)
                                                                      .ToListAsync(cancellationToken);

            // Validar se todas as entradas foram encontradas
            if (financialEntries.Count != createInvoiceDTO.FinancialEntryIds.Count)
            {
                var foundIds = financialEntries.Select(fe => fe.FinancialEntryId).ToList();
                var missingIds = createInvoiceDTO.FinancialEntryIds.Except(foundIds).ToList();
                return Result<CreateInvoiceResultDTO>.Failure(
                    $"Algumas entradas financeiras não foram encontradas, não estão confirmadas ou já estão faturadas. IDs: {string.Join(", ", missingIds)}",
                    ResultErrorType.ValidationError);
            }

            // Calcular o total do invoice
            decimal totalAmount = financialEntries.Sum(fe => fe.Type == EntryType.Debit ? fe.Amount : -fe.Amount);

            if (totalAmount <= 0)
                return Result<CreateInvoiceResultDTO>.Failure("O valor total da fatura deve ser maior que zero", ResultErrorType.ValidationError);

            InvoicePeriod invoicePeriod = periodCalculator.Calculate(financialEntries, contract);

            // Gerar notas padrão se não fornecidas
            string defaultNotes = $"Fatura gerada automaticamente para {financialEntries.Count} entrada(s) financeira(s)";
            string notes = createInvoiceDTO.Notes ?? defaultNotes;

            // Criar o invoice
            Invoice invoice = new()
            {
                CompanyId = createInvoiceDTO.CompanyId,
                ContractId = createInvoiceDTO.ContractId,
                PeriodStart = invoicePeriod.Start,
                PeriodEnd = invoicePeriod.End,
                TotalAmount = totalAmount,
                Status = InvoiceStatus.Open,
                DueDate = createInvoiceDTO.DueDate,
                Notes = notes.SafeTrimAndTruncateOrEmpty(1000)
            };

            await dataContext.Get<Invoice>().AddAsync(invoice, cancellationToken);
            await dataContext.SaveChangesAsync(cancellationToken);

            // Associar as entradas financeiras ao invoice e atualizar status para Invoiced
            foreach (FinancialEntry entry in financialEntries)
            {
                entry.InvoiceId = invoice.InvoiceId;
                entry.Status = FinancialEntryStatus.Invoiced; // Confirmed → Invoiced (não altera saldo)
                dataContext.Get<FinancialEntry>().Update(entry);
            }

            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            // Preparar o resultado
            CreateInvoiceResultDTO result = new()
            {
                InvoiceId = invoice.InvoiceId,
                CompanyId = invoice.CompanyId,
                ContractId = invoice.ContractId,
                PeriodStart = invoice.PeriodStart,
                PeriodEnd = invoice.PeriodEnd,
                BillingPeriod = contract.BillingPeriod,
                TotalAmount = invoice.TotalAmount,
                Status = invoice.Status,
                DueDate = invoice.DueDate,
                Notes = invoice.Notes,
                CreatedAt = invoice.CreatedAt,
                Company = new GetCompanyResultDTO
                {
                    CompanyId = company.CompanyId,
                    Name = company.Name,
                    Cnpj = company.Cnpj,
                    Email = company.Email,
                    Phone = company.Phone,
                    PixKey = company.PixKey,
                    SocialMedia = company.SocialMedia
                },
                Contract = new GetContractResultDTO
                {
                    ContractId = contract.ContractId,
                    CompanyId = contract.CompanyId,
                    Status = contract.Status,
                    BillingPeriod = contract.BillingPeriod,
                    BillingType = contract.BillingType,
                    FeeAmount = contract.FeeAmount,
                    CreatedAt = contract.CreatedAt,
                    UpdatedAt = contract.UpdatedAt
                },
                Entries = [.. financialEntries.Select(fe => new QueryFinancialEntriesResultDTO
                {
                    FinancialEntryId = fe.FinancialEntryId,
                    CompanyId = fe.CompanyId,
                    OrderId = fe.OrderId,
                    ContractId = fe.ContractId,
                    Amount = fe.Amount,
                    Type = fe.Type,
                    SubType = fe.SubType,
                    Status = fe.Status,
                    Notes = fe.Notes,
                    CreatedAt = fe.CreatedAt,
                    UpdatedAt = fe.UpdatedAt
                })],
                TotalEntriesCount = financialEntries.Count
            };

            return Result<CreateInvoiceResultDTO>.Success("Fatura criada com sucesso", result);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<CreateInvoiceResultDTO>.Failure($"Erro interno ao criar fatura: {ex.Message}", ResultErrorType.BusinessError);
        }
    }
}