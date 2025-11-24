using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;
using System.ComponentModel;

namespace OnTrack.Application.UseCases.Financial;

public class QueryInvoicesUseCase(IDataContext dataContext, IUserContextService userContextService) : IQueryInvoicesUseCase
{
    public async Task<Result<GetItemsQueryResultDTO<QueryInvoicesResultDTO>>> ExecuteAsync(QueryInvoicesDTO queryInvoicesDTO, CancellationToken cancellationToken)
    {
        IQueryable<Invoice> query = dataContext.Get<Invoice>()
                                               .Where(x => x.DeletedAt == null);

        UserContext userContext = userContextService.GetUserContext();

        // Apply user context filtering
        switch (userContext.Type)
        {
            case UserType.Merchant:
                if (userContext.CompanyId is null)
                    return Result<GetItemsQueryResultDTO<QueryInvoicesResultDTO>>.Failure(
                        "Usuário merchant deve estar associado a uma empresa",
                        ResultErrorType.Unauthorized);
                query = query.Where(x => x.CompanyId == userContext.CompanyId);
                break;
            case UserType.Courier:
                return Result<GetItemsQueryResultDTO<QueryInvoicesResultDTO>>.Failure(
                    "Usuário courier não tem permissão para acessar faturas",
                    ResultErrorType.Unauthorized);
        }

        // Apply filters
        if (queryInvoicesDTO.CompanyId is not null)
        {
            // Admin/Root/Operator can filter by company, Merchant can only see their own company
            if (userContext.Type == UserType.Merchant && queryInvoicesDTO.CompanyId != userContext.CompanyId)
            {
                return Result<GetItemsQueryResultDTO<QueryInvoicesResultDTO>>.Failure(
                    "Usuário não autorizado a consultar faturas de outra empresa",
                    ResultErrorType.Unauthorized);
            }
            query = query.Where(x => x.CompanyId == queryInvoicesDTO.CompanyId);
        }

        if (queryInvoicesDTO.InvoiceId is not null)
        {
            query = query.Where(x => x.InvoiceId == queryInvoicesDTO.InvoiceId);
        }

        if (queryInvoicesDTO.ContractId is not null)
        {
            query = query.Where(x => x.ContractId == queryInvoicesDTO.ContractId);
        }

        if (queryInvoicesDTO.MinAmount is not null)
        {
            query = query.Where(x => x.TotalAmount >= queryInvoicesDTO.MinAmount);
        }

        if (queryInvoicesDTO.MaxAmount is not null)
        {
            query = query.Where(x => x.TotalAmount <= queryInvoicesDTO.MaxAmount);
        }

        if (queryInvoicesDTO.DueDateStart is not null)
        {
            query = query.Where(x => x.DueDate >= queryInvoicesDTO.DueDateStart);
        }

        if (queryInvoicesDTO.DueDateEnd is not null)
        {
            query = query.Where(x => x.DueDate <= queryInvoicesDTO.DueDateEnd);
        }

        if (queryInvoicesDTO.PeriodStart is not null)
        {
            query = query.Where(x => x.PeriodStart >= queryInvoicesDTO.PeriodStart);
        }

        if (queryInvoicesDTO.PeriodEnd is not null)
        {
            query = query.Where(x => x.PeriodEnd <= queryInvoicesDTO.PeriodEnd);
        }

        if (queryInvoicesDTO.StartDate is not null)
        {
            query = query.Where(x => x.CreatedAt >= queryInvoicesDTO.StartDate);
        }

        if (queryInvoicesDTO.EndDate is not null)
        {
            query = query.Where(x => x.CreatedAt <= queryInvoicesDTO.EndDate);
        }

        // Filter by invoice statuses
        List<InvoiceStatus> statuses = [.. queryInvoicesDTO.Statuses
                                                          .Where(Enum.IsDefined)
                                                          .Distinct()];
        if (statuses.Count > 0)
        {
            query = query.Where(x => statuses.Contains(x.Status));
        }

        // Filter paid invoices if requested
        if (!queryInvoicesDTO.IncludePaidInvoices)
        {
            query = query.Where(x => x.Status != InvoiceStatus.Paid);
        }

        // Filter overdue only if requested
        if (queryInvoicesDTO.IncludeOverdueOnly)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            query = query.Where(x => x.DueDate < now && x.Status != InvoiceStatus.Paid && x.Status != InvoiceStatus.Cancelled);
        }

        query = ApplySorting(query, queryInvoicesDTO);

        // Execute query with proper joins
        DateTimeOffset currentDate = DateTimeOffset.UtcNow;

        List<QueryInvoicesResultDTO> results = await (from invoice in query
                                                      join company in dataContext.Get<Company>() on invoice.CompanyId equals company.CompanyId into companies
                                                      from c in companies.DefaultIfEmpty()
                                                      join contract in dataContext.Get<Contract>() on invoice.ContractId equals contract.ContractId into contracts
                                                      from ct in contracts.DefaultIfEmpty()
                                                      where (c == null || c.DeletedAt == null) &&
                                                            (ct == null || ct.DeletedAt == null)
                                                      select new
                                                      {
                                                          Invoice = invoice,
                                                          Company = c,
                                                          Contract = ct
                                                      })
                                                      .Select(x => new QueryInvoicesResultDTO
                                                      {
                                                          InvoiceId = x.Invoice.InvoiceId,
                                                          CompanyId = x.Invoice.CompanyId,
                                                          ContractId = x.Invoice.ContractId,
                                                          PeriodStart = x.Invoice.PeriodStart,
                                                          PeriodEnd = x.Invoice.PeriodEnd,
                                                          TotalAmount = x.Invoice.TotalAmount,
                                                          Status = x.Invoice.Status,
                                                          DueDate = x.Invoice.DueDate,
                                                          Notes = x.Invoice.Notes,
                                                          CreatedAt = x.Invoice.CreatedAt,
                                                          UpdatedAt = x.Invoice.UpdatedAt,
                                                          Company = x.Company != null ? new GetCompanyResultDTO
                                                          {
                                                              CompanyId = x.Company.CompanyId,
                                                              Name = x.Company.Name,
                                                              Cnpj = x.Company.Cnpj,
                                                              Email = x.Company.Email,
                                                              Phone = x.Company.Phone,
                                                              PixKey = x.Company.PixKey,
                                                              SocialMedia = x.Company.SocialMedia
                                                          } : null,
                                                          Contract = x.Contract != null ? new GetContractResultDTO
                                                          {
                                                              ContractId = x.Contract.ContractId,
                                                              CompanyId = x.Contract.CompanyId,
                                                              Status = x.Contract.Status,
                                                              BillingPeriod = x.Contract.BillingPeriod,
                                                              BillingType = x.Contract.BillingType,
                                                              FeeAmount = x.Contract.FeeAmount,
                                                              CreatedAt = x.Contract.CreatedAt,
                                                              UpdatedAt = x.Contract.UpdatedAt
                                                          } : null,
                                                          IsOverdue = x.Invoice.DueDate < currentDate &&
                                                                     x.Invoice.Status != InvoiceStatus.Paid &&
                                                                     x.Invoice.Status != InvoiceStatus.Cancelled,
                                                          DaysUntilDue = (int)(x.Invoice.DueDate - currentDate).TotalDays
                                                      })
                                                      .Skip(queryInvoicesDTO.Offset)
                                                      .Take(queryInvoicesDTO.Limit)
                                                      .AsNoTracking()
                                                      .ToListAsync(cancellationToken);

        int totalItems = await query.CountAsync(cancellationToken);

        GetItemsQueryResultDTO<QueryInvoicesResultDTO> result = new()
        {
            Limit = queryInvoicesDTO.Limit,
            Offset = queryInvoicesDTO.Offset,
            TotalItems = totalItems,
            Results = results
        };

        return Result<GetItemsQueryResultDTO<QueryInvoicesResultDTO>>.Success("Faturas obtidas com sucesso", result);
    }

    private static IQueryable<Invoice> ApplySorting(IQueryable<Invoice> query, QueryInvoicesDTO queryDto)
    {
        string? sortBy = queryDto.SortBy?.ToLower();
        bool isDescending = queryDto.SortDirection == ListSortDirection.Descending;

        query = sortBy switch
        {
            "amount" or "totalamount" => isDescending ? query.OrderByDescending(i => i.TotalAmount) : query.OrderBy(i => i.TotalAmount),
            "status" => isDescending ? query.OrderByDescending(i => i.Status) : query.OrderBy(i => i.Status),
            "duedate" => isDescending ? query.OrderByDescending(i => i.DueDate) : query.OrderBy(i => i.DueDate),
            "companyid" => isDescending ? query.OrderByDescending(i => i.CompanyId) : query.OrderBy(i => i.CompanyId),
            "contractid" => isDescending ? query.OrderByDescending(i => i.ContractId) : query.OrderBy(i => i.ContractId),
            "periodstart" => isDescending ? query.OrderByDescending(i => i.PeriodStart) : query.OrderBy(i => i.PeriodStart),
            "periodend" => isDescending ? query.OrderByDescending(i => i.PeriodEnd) : query.OrderBy(i => i.PeriodEnd),
            "date" or "createdat" => isDescending ? query.OrderByDescending(i => i.CreatedAt) : query.OrderBy(i => i.CreatedAt),
            _ or "invoiceid" => isDescending ? query.OrderByDescending(i => i.InvoiceId) : query.OrderBy(i => i.InvoiceId),
        };

        return query;
    }
}