using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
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

public class QueryCompanyBalanceUseCase(IDataContext dataContext, IUserContextService userContextService) : IQueryCompanyBalanceUseCase
{
    public async Task<Result<GetItemsQueryResultDTO<QueryCompanyBalanceResultDTO>>> ExecuteAsync(QueryCompanyBalanceDTO queryCompanyBalanceDTO, CancellationToken cancellationToken)
    {
        IQueryable<CompanyBalance> query = dataContext.Get<CompanyBalance>()
                                                      .Where(x => x.DeletedAt == null);

        UserContext userContext = userContextService.GetUserContext();

        // Apply user context filtering
        switch (userContext.Type)
        {
            case UserType.Merchant:
                if (userContext.CompanyId is null)
                    return Result<GetItemsQueryResultDTO<QueryCompanyBalanceResultDTO>>.Failure(
                        "Usuário merchant deve estar associado a uma empresa",
                        ResultErrorType.Unauthorized);
                query = query.Where(x => x.CompanyId == userContext.CompanyId);
                break;
            case UserType.Courier:
                return Result<GetItemsQueryResultDTO<QueryCompanyBalanceResultDTO>>.Failure(
                    "Usuário courier não tem permissão para acessar saldos de empresas",
                    ResultErrorType.Unauthorized);
        }

        // Apply filters
        if (queryCompanyBalanceDTO.CompanyId is not null)
        {
            // Admin/Root/Operator can filter by company, Merchant can only see their own company
            if (userContext.Type == UserType.Merchant && queryCompanyBalanceDTO.CompanyId != userContext.CompanyId)
            {
                return Result<GetItemsQueryResultDTO<QueryCompanyBalanceResultDTO>>.Failure(
                    "Usuário não autorizado a consultar saldo de outra empresa",
                    ResultErrorType.Unauthorized);
            }
            query = query.Where(x => x.CompanyId == queryCompanyBalanceDTO.CompanyId);
        }

        if (queryCompanyBalanceDTO.MinBalance is not null)
        {
            query = query.Where(x => x.AccumulatedBalance >= queryCompanyBalanceDTO.MinBalance);
        }

        if (queryCompanyBalanceDTO.MaxBalance is not null)
        {
            query = query.Where(x => x.AccumulatedBalance <= queryCompanyBalanceDTO.MaxBalance);
        }

        if (!queryCompanyBalanceDTO.IncludeZeroBalance)
        {
            query = query.Where(x => x.AccumulatedBalance != 0);
        }

        if (queryCompanyBalanceDTO.StartDate is not null)
        {
            query = query.Where(x => x.CreatedAt >= queryCompanyBalanceDTO.StartDate);
        }

        if (queryCompanyBalanceDTO.EndDate is not null)
        {
            query = query.Where(x => x.CreatedAt <= queryCompanyBalanceDTO.EndDate);
        }

        query = ApplySorting(query, queryCompanyBalanceDTO);

        // Execute query with proper joins and aggregations
        List<QueryCompanyBalanceResultDTO> results = await (from cb in query
                                                            join c in dataContext.Get<Company>() on cb.CompanyId equals c.CompanyId into companies
                                                            from company in companies.DefaultIfEmpty()
                                                            where company != null && company.DeletedAt == null
                                                            select new
                                                            {
                                                                CompanyBalance = cb,
                                                                Company = company
                                                            })
                                                            .GroupJoin(
                                                                dataContext.Get<FinancialEntry>().Where(fe => fe.DeletedAt == null),
                                                                cb => cb.CompanyBalance.CompanyId,
                                                                fe => fe.CompanyId,
                                                                (cb, entries) => new
                                                                {
                                                                    cb.CompanyBalance,
                                                                    cb.Company,
                                                                    Entries = entries
                                                                })
                                                            .Select(x => new QueryCompanyBalanceResultDTO
                                                            {
                                                                CompanyBalanceId = x.CompanyBalance.CompanyBalanceId,
                                                                CompanyId = x.CompanyBalance.CompanyId,
                                                                AccumulatedBalance = x.CompanyBalance.AccumulatedBalance,
                                                                CreatedAt = x.CompanyBalance.CreatedAt,
                                                                UpdatedAt = x.CompanyBalance.UpdatedAt,
                                                                IsStale = x.CompanyBalance.IsStale,
                                                                Company = new GetCompanyResultDTO
                                                                {
                                                                    CompanyId = x.Company.CompanyId,
                                                                    Name = x.Company.Name,
                                                                    Cnpj = x.Company.Cnpj,
                                                                    Email = x.Company.Email,
                                                                    Phone = x.Company.Phone,
                                                                    PixKey = x.Company.PixKey,
                                                                    SocialMedia = x.Company.SocialMedia
                                                                },
                                                                TotalEntries = x.Entries.Count(),
                                                                TotalDebits = x.Entries.Where(e => e.Type == EntryType.Debit).Sum(e => e.Amount),
                                                                TotalCredits = x.Entries.Where(e => e.Type == EntryType.Credit).Sum(e => e.Amount),
                                                                LastTransactionDate = x.Entries.Any() ? x.Entries.Max(e => e.CreatedAt) : (DateTimeOffset?)null
                                                            })
                                                            .Skip(queryCompanyBalanceDTO.Offset)
                                                            .Take(queryCompanyBalanceDTO.Limit)
                                                            .AsNoTracking()
                                                            .ToListAsync(cancellationToken);

        int totalItems = await query.CountAsync(cancellationToken);

        GetItemsQueryResultDTO<QueryCompanyBalanceResultDTO> result = new()
        {
            Limit = queryCompanyBalanceDTO.Limit,
            Offset = queryCompanyBalanceDTO.Offset,
            TotalItems = totalItems,
            Results = results
        };

        return Result<GetItemsQueryResultDTO<QueryCompanyBalanceResultDTO>>.Success("Saldos das empresas obtidos com sucesso", result);
    }

    private static IQueryable<CompanyBalance> ApplySorting(IQueryable<CompanyBalance> query, QueryCompanyBalanceDTO queryDto)
    {
        string? sortBy = queryDto.SortBy?.ToLower();
        bool isDescending = queryDto.SortDirection == ListSortDirection.Descending;

        query = sortBy switch
        {
            "balance" or "accumulatedbalance" => isDescending ? query.OrderByDescending(cb => cb.AccumulatedBalance) : query.OrderBy(cb => cb.AccumulatedBalance),
            "companyid" => isDescending ? query.OrderByDescending(cb => cb.CompanyId) : query.OrderBy(cb => cb.CompanyId),
            "date" or "createdat" => isDescending ? query.OrderByDescending(cb => cb.CreatedAt) : query.OrderBy(cb => cb.CreatedAt),
            "updatedat" => isDescending ? query.OrderByDescending(cb => cb.UpdatedAt) : query.OrderBy(cb => cb.UpdatedAt),
            "isstale" => isDescending ? query.OrderByDescending(cb => cb.IsStale) : query.OrderBy(cb => cb.IsStale),
            _ or "companybalanceid" => isDescending ? query.OrderByDescending(cb => cb.CompanyBalanceId) : query.OrderBy(cb => cb.CompanyBalanceId),
        };

        return query;
    }
}