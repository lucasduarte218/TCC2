using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Contracts;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Contracts;

public class QueryContractsUseCase(IDataContext dataContext, IUserContextService userContextService) : IQueryContractsUseCase
{
    public async Task<Result<GetItemsQueryResultDTO<GetContractResultDTO>>> ExecuteAsync(QueryContractsDTO queryContractsDTO, CancellationToken cancellationToken)
    {
        try
        {
            IQueryable<Contract> query = dataContext.Get<Contract>()
                                                    .AsNoTracking()
                                                    .Where(c => c.DeletedAt == null);

            UserContext userContext = userContextService.GetUserContext();

            long? companyId = userContext.CompanyId ?? queryContractsDTO.CompanyId;

            if (companyId is not null)
            {
                query = query.Where(c => c.CompanyId == companyId);
            }

            List<ContractStatus> statuses = [.. queryContractsDTO.Status
                                                           .Where(Enum.IsDefined)
                                                           .Distinct()];

            if (statuses.Count > 0)
            {
                query = query.Where(c => statuses.Contains(c.Status));
            }

            query = ApplySorting(query, queryContractsDTO);

            List<GetContractResultDTO> list = await query
                                                     .Select(c => new GetContractResultDTO
                                                     {
                                                         ContractId = c.ContractId,
                                                         CompanyId = c.CompanyId,
                                                         Status = c.Status,
                                                         BillingPeriod = c.BillingPeriod,
                                                         BillingType = c.BillingType,
                                                         BillingAnchorDay = c.BillingAnchorDay,
                                                         BillingAnchorWeekStart = c.BillingAnchorWeekStart,
                                                         FeeAmount = c.FeeAmount,
                                                         CreatedAt = c.CreatedAt,
                                                         UpdatedAt = c.UpdatedAt,
                                                     })
                                                     .Skip(queryContractsDTO.Offset)
                                                     .Take(queryContractsDTO.Limit)
                                                     .ToListAsync(cancellationToken);

            GetItemsQueryResultDTO<GetContractResultDTO> result = new()
            {
                Limit = queryContractsDTO.Limit,
                Offset = queryContractsDTO.Offset,
                Results = list,
                TotalItems = await query.CountAsync(cancellationToken)
            };

            return Result<GetItemsQueryResultDTO<GetContractResultDTO>>.Success("Contratos obtidos com sucesso", result);
        }
        catch (Exception ex)
        {
            return Result<GetItemsQueryResultDTO<GetContractResultDTO>>.Failure($"Erro interno ao consultar contratos: {ex.Message}", ResultErrorType.BusinessError);
        }
    }

    private static IQueryable<Contract> ApplySorting(IQueryable<Contract> query, GetItemsQueryDTO getItemsQuery)
    {
        string? sortBy = getItemsQuery.SortBy?.ToLower();
        bool isDescending = getItemsQuery.SortDirection == System.ComponentModel.ListSortDirection.Descending;

        query = sortBy switch
        {
            "status" => isDescending ? query.OrderByDescending(c => c.Status) : query.OrderBy(u => u.Status),
            "company" => (isDescending ? query.OrderByDescending(c => c.Company.Name) : query.OrderBy(u => u.Company.Name)).ThenBy(c => c.CompanyId),
            "feeamount" => isDescending ? query.OrderByDescending(c => c.FeeAmount) : query.OrderBy(c => c.FeeAmount),
            "date" => isDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
            _ => isDescending ? query.OrderByDescending(c => c.ContractId) : query.OrderBy(c => c.ContractId),
        };

        return query;
    }
}