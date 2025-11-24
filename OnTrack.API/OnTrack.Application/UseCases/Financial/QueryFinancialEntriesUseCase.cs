using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Financial;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;
using System.ComponentModel;

namespace OnTrack.Application.UseCases.Financial;

public class QueryFinancialEntriesUseCase(IDataContext dataContext, IUserContextService userContextService) : IQueryFinancialEntriesUseCase
{
    public async Task<Result<GetItemsQueryResultDTO<QueryFinancialEntriesResultDTO>>> ExecuteAsync(QueryFinancialEntriesDTO queryFinancialEntriesDTO, CancellationToken cancellationToken)
    {
        IQueryable<FinancialEntry> query = dataContext.Get<FinancialEntry>()
                                                      .Where(x => x.DeletedAt == null);

        UserContext userContext = userContextService.GetUserContext();

        switch (userContext.Type)
        {
            case UserType.Merchant:
                if (userContext.CompanyId is null)
                    return Result<GetItemsQueryResultDTO<QueryFinancialEntriesResultDTO>>.Failure(
                        "Usuário merchant deve estar associado a uma empresa",
                        ResultErrorType.Unauthorized);
                query = query.Where(x => x.CompanyId == userContext.CompanyId);
                break;
            case UserType.Courier:
                return Result<GetItemsQueryResultDTO<QueryFinancialEntriesResultDTO>>.Failure(
                    "Usuário courier não tem permissão para acessar entradas financeiras",
                    ResultErrorType.Unauthorized);
        }

        if (queryFinancialEntriesDTO.CompanyId is not null)
        {
            if (userContext.Type == UserType.Merchant && queryFinancialEntriesDTO.CompanyId != userContext.CompanyId)
            {
                return Result<GetItemsQueryResultDTO<QueryFinancialEntriesResultDTO>>.Failure(
                    "Usuário não autorizado a consultar entradas financeiras de outra empresa",
                    ResultErrorType.Unauthorized);
            }
            query = query.Where(x => x.CompanyId == queryFinancialEntriesDTO.CompanyId);
        }

        if (queryFinancialEntriesDTO.OrderId is not null)
        {
            query = query.Where(x => x.OrderId == queryFinancialEntriesDTO.OrderId);
        }

        if (queryFinancialEntriesDTO.ContractId is not null)
        {
            query = query.Where(x => x.ContractId == queryFinancialEntriesDTO.ContractId);
        }

        if (queryFinancialEntriesDTO.StartDate is not null)
        {
            query = query.Where(x => x.CreatedAt >= queryFinancialEntriesDTO.StartDate);
        }

        if (queryFinancialEntriesDTO.EndDate is not null)
        {
            query = query.Where(x => x.CreatedAt <= queryFinancialEntriesDTO.EndDate);
        }

        // Filter by entry types
        List<EntryType> entryTypes = [.. queryFinancialEntriesDTO.Types
                                                                 .Where(Enum.IsDefined)
                                                                 .Distinct()];
        if (entryTypes.Count > 0)
        {
            query = query.Where(x => entryTypes.Contains(x.Type));
        }

        // Filter by entry subtypes
        List<EntrySubType> subTypes = [.. queryFinancialEntriesDTO.SubTypes
                                                                       .Where(Enum.IsDefined)
                                                                       .Distinct()];
        if (subTypes.Count > 0)
        {
            query = query.Where(x => subTypes.Contains(x.SubType));
        }

        // Filter by statuses
        List<FinancialEntryStatus> statuses = [.. queryFinancialEntriesDTO.Statuses
                                                                          .Where(Enum.IsDefined)
                                                                          .Distinct()];
        if (statuses.Count > 0)
        {
            query = query.Where(x => statuses.Contains(x.Status));
        }

        query = ApplySorting(query, queryFinancialEntriesDTO);

        List<QueryFinancialEntriesResultDTO> results = await (from fe in query
                                                              join c in dataContext.Get<Company>() on fe.CompanyId equals c.CompanyId into companies
                                                              from company in companies.DefaultIfEmpty()
                                                              join o in dataContext.Get<Order>() on fe.OrderId equals o.OrderId into orders
                                                              from order in orders.DefaultIfEmpty()
                                                              select new QueryFinancialEntriesResultDTO
                                                              {
                                                                  FinancialEntryId = fe.FinancialEntryId,
                                                                  CompanyId = fe.CompanyId,
                                                                  OrderId = fe.OrderId,
                                                                  ContractId = fe.ContractId,
                                                                  Description = fe.Description,
                                                                  InvoiceId = fe.InvoiceId,
                                                                  OriginInvoiceId = fe.OriginInvoiceId,
                                                                  Amount = fe.Amount,
                                                                  Type = fe.Type,
                                                                  SubType = fe.SubType,
                                                                  Status = fe.Status,
                                                                  Notes = fe.Notes,
                                                                  CreatedAt = fe.CreatedAt,
                                                                  UpdatedAt = fe.UpdatedAt,
                                                                  Company = company != null ? new GetCompanyResultDTO
                                                                  {
                                                                      CompanyId = company.CompanyId,
                                                                      Name = company.Name
                                                                  } : null,
                                                                  Order = order != null ? new GetOrderResultDTO
                                                                  {
                                                                      OrderId = order.OrderId,
                                                                      Description = order.Description,
                                                                      Status = order.Status,
                                                                      Type = order.Type,
                                                                      CustomerName = order.CustomerName,
                                                                      CreatedAt = order.CreatedAt
                                                                  } : null
                                                              })
                                                              .Skip(queryFinancialEntriesDTO.Offset)
                                                              .Take(queryFinancialEntriesDTO.Limit)
                                                              .AsNoTracking()
                                                              .ToListAsync(cancellationToken);

        int totalItems = await query.CountAsync(cancellationToken);

        GetItemsQueryResultDTO<QueryFinancialEntriesResultDTO> result = new()
        {
            Limit = queryFinancialEntriesDTO.Limit,
            Offset = queryFinancialEntriesDTO.Offset,
            TotalItems = totalItems,
            Results = results
        };

        return Result<GetItemsQueryResultDTO<QueryFinancialEntriesResultDTO>>.Success("Entradas financeiras obtidas com sucesso", result);
    }

    private static IQueryable<FinancialEntry> ApplySorting(IQueryable<FinancialEntry> query, QueryFinancialEntriesDTO queryDto)
    {
        string? sortBy = queryDto.SortBy?.ToLower();
        bool isDescending = queryDto.SortDirection == ListSortDirection.Descending;

        query = sortBy switch
        {
            "amount" => isDescending ? query.OrderByDescending(fe => fe.Amount) : query.OrderBy(fe => fe.Amount),
            "type" => isDescending ? query.OrderByDescending(fe => fe.Type) : query.OrderBy(fe => fe.Type),
            "subtype" => isDescending ? query.OrderByDescending(fe => fe.SubType) : query.OrderBy(fe => fe.SubType),
            "status" => isDescending ? query.OrderByDescending(fe => fe.Status) : query.OrderBy(fe => fe.Status),
            "companyid" => isDescending ? query.OrderByDescending(fe => fe.CompanyId) : query.OrderBy(fe => fe.CompanyId),
            "orderid" => isDescending ? query.OrderByDescending(fe => fe.OrderId) : query.OrderBy(fe => fe.OrderId),
            "date" or "createdat" => isDescending ? query.OrderByDescending(fe => fe.CreatedAt) : query.OrderBy(fe => fe.CreatedAt),
            _ or "financialentryid" => isDescending ? query.OrderByDescending(fe => fe.FinancialEntryId) : query.OrderBy(fe => fe.FinancialEntryId),
        };

        return query;
    }
}