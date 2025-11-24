using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Financial;

public class GetInvoiceDetailsUseCase(IDataContext dataContext, IUserContextService userContextService) : IGetInvoiceDetailsUseCase
{
    public async Task<Result<GetInvoiceDetailsResultDTO>> ExecuteAsync(long invoiceId, CancellationToken cancellationToken)
    {
        UserContext userContext = userContextService.GetUserContext();

        // Buscar invoice com informações relacionadas em uma única consulta
        Invoice? invoice = await dataContext.Get<Invoice>()
            .Where(i => i.InvoiceId == invoiceId && i.DeletedAt == null)
            .Include(i => i.Company)
            .Include(i => i.Contract)
            .Include(i => i.Payments)
                .ThenInclude(p => p.ConfirmedBy)
            .Include(i => i.CreatedBy)
            .FirstOrDefaultAsync(cancellationToken);

        if (invoice is null)
            return Result<GetInvoiceDetailsResultDTO>.Failure("Fatura não encontrada", ResultErrorType.NotFound);

        // Verificar permissões
        if (userContext.Type == UserType.Merchant && userContext.CompanyId != invoice.CompanyId)
            return Result<GetInvoiceDetailsResultDTO>.Failure("Usuário não autorizado a visualizar esta fatura", ResultErrorType.Unauthorized);

        if (userContext.Type == UserType.Courier)
            return Result<GetInvoiceDetailsResultDTO>.Failure("Usuário courier não tem permissão para visualizar faturas", ResultErrorType.Unauthorized);

        // Buscar as linhas da fatura (entries com InvoiceId)
        var lines = await dataContext.Get<FinancialEntry>()
            .Where(fe => fe.InvoiceId == invoiceId && fe.DeletedAt == null)
            .OrderByDescending(fe => fe.CreatedAt)
            .Select(fe => new QueryFinancialEntriesResultDTO
            {
                FinancialEntryId = fe.FinancialEntryId,
                CompanyId = fe.CompanyId,
                OrderId = fe.OrderId,
                ContractId = fe.ContractId,
                InvoiceId = fe.InvoiceId,
                OriginInvoiceId = fe.OriginInvoiceId,
                Amount = fe.Amount,
                Type = fe.Type,
                SubType = fe.SubType,
                Status = fe.Status,
                Notes = fe.Notes,
                Description = fe.Description,
                CreatedAt = fe.CreatedAt,
                UpdatedAt = fe.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        // Buscar as entradas relacionadas (entries com OriginInvoiceId)
        var relatedEntries = await dataContext.Get<FinancialEntry>()
            .Where(fe => fe.OriginInvoiceId == invoiceId && fe.InvoiceId == null && fe.DeletedAt == null)
            .OrderByDescending(fe => fe.CreatedAt)
            .Select(fe => new QueryFinancialEntriesResultDTO
            {
                FinancialEntryId = fe.FinancialEntryId,
                CompanyId = fe.CompanyId,
                OrderId = fe.OrderId,
                ContractId = fe.ContractId,
                InvoiceId = fe.InvoiceId,
                OriginInvoiceId = fe.OriginInvoiceId,
                Amount = fe.Amount,
                Type = fe.Type,
                SubType = fe.SubType,
                Status = fe.Status,
                Notes = fe.Notes,
                Description = fe.Description,
                CreatedAt = fe.CreatedAt,
                UpdatedAt = fe.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        // Mapear os pagamentos associados
        var payments = invoice.Payments
            .Where(p => p.DeletedAt == null)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new GetInvoicePaymentResultDTO
            {
                InvoicePaymentId = p.InvoicePaymentId,
                InvoiceId = p.InvoiceId,
                Amount = p.Amount,
                Method = p.Method,
                Status = p.Status,
                PaymentDate = p.PaymentDate,
                ConfirmedAt = p.ConfirmedAt,
                TransactionReference = p.TransactionReference,
                Comments = p.Comments,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                ConfirmedBy = p.ConfirmedBy != null ? new GetUserResultDTO
                {
                    UserId = p.ConfirmedBy.UserId,
                    Name = p.ConfirmedBy.Name,
                    Username = p.ConfirmedBy.Username,
                    Email = p.ConfirmedBy.Email,
                    Type = p.ConfirmedBy.Type
                } : null
            })
            .ToList();

        // Montar o resultado
        GetInvoiceDetailsResultDTO result = new()
        {
            InvoiceId = invoice.InvoiceId,
            CompanyId = invoice.CompanyId,
            ContractId = invoice.ContractId,
            PeriodStart = invoice.PeriodStart,
            PeriodEnd = invoice.PeriodEnd,
            TotalAmount = invoice.TotalAmount,
            Status = invoice.Status,
            DueDate = invoice.DueDate,
            Notes = invoice.Notes,
            CreatedAt = invoice.CreatedAt,
            UpdatedAt = invoice.UpdatedAt,

            // Informações do criador
            CreatedBy = invoice.CreatedBy != null ? new GetUserResultDTO
            {
                UserId = invoice.CreatedBy.UserId,
                Name = invoice.CreatedBy.Name,
                Username = invoice.CreatedBy.Username,
                Email = invoice.CreatedBy.Email,
                Type = invoice.CreatedBy.Type
            } : null,

            // Informações relacionadas
            Company = invoice.Company != null ? new GetCompanyResultDTO
            {
                CompanyId = invoice.Company.CompanyId,
                Name = invoice.Company.Name,
                Cnpj = invoice.Company.Cnpj,
                Email = invoice.Company.Email,
                Phone = invoice.Company.Phone,
                PixKey = invoice.Company.PixKey,
                SocialMedia = invoice.Company.SocialMedia
            } : null,

            Contract = invoice.Contract != null ? new GetContractResultDTO
            {
                ContractId = invoice.Contract.ContractId,
                CompanyId = invoice.Contract.CompanyId,
                Status = invoice.Contract.Status,
                BillingPeriod = invoice.Contract.BillingPeriod,
                BillingType = invoice.Contract.BillingType,
                FeeAmount = invoice.Contract.FeeAmount,
                CreatedAt = invoice.Contract.CreatedAt,
                UpdatedAt = invoice.Contract.UpdatedAt
            } : null,

            // Linhas da fatura
            Lines = lines,
            // Entradas relacionadas
            RelatedEntries = relatedEntries,
            // Pagamentos associados
            Payments = payments,            
        };

        return Result<GetInvoiceDetailsResultDTO>.Success("Detalhes da fatura obtidos com sucesso", result);
    }
}