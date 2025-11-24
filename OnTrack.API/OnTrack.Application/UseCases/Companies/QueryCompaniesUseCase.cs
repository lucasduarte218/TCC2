using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Companies;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Companies;

public class QueryCompaniesUseCase(IDataContext dataContext, IUserContextService userContextService) : IQueryCompaniesUseCase
{
    public async Task<Result<GetItemsQueryResultDTO<GetCompanyResultDTO>>> ExecuteAsync(QueryCompaniesDTO queryCompaniesDTO, CancellationToken cancellationToken)
    {
        try
        {
            IQueryable<Company> companyQuery = dataContext.Get<Company>()
                                                          .AsNoTracking()
                                                          .Where(c => c.DeletedAt == null);

            IQueryable<Contract> contractQuery = dataContext.Get<Contract>();

            UserContext userContext = userContextService.GetUserContext();

            if (userContext.CompanyId is not null)
            {
                companyQuery = companyQuery.Where(c => c.CompanyId == userContext.CompanyId);
            }

            switch (userContext.Type)
            {
                case UserType.Courier:
                    return Result<GetItemsQueryResultDTO<GetCompanyResultDTO>>.Failure("Seu tipo de usuário não tem permissão para consultar empresas", ResultErrorType.Unauthorized);

                case UserType.Merchant:
                    if (userContext.CompanyId is null)
                        return Result<GetItemsQueryResultDTO<GetCompanyResultDTO>>.Failure("Usuário merchant não está associado a nenhuma empresa", ResultErrorType.Unauthorized);
                    companyQuery = companyQuery.Where(c => c.CompanyId == userContext.CompanyId);
                    break;
            }

            if (!string.IsNullOrWhiteSpace(queryCompaniesDTO.QueryTerm))
            {
                companyQuery = companyQuery.Where(c => c.Name.Contains(queryCompaniesDTO.QueryTerm));
            }

            companyQuery = ApplySorting(companyQuery, queryCompaniesDTO);

            var joinQuery = from company in companyQuery
                            join contract in contractQuery
                            on new { company.CompanyId, DeletedAt = (DateTimeOffset?)null } equals new { contract.CompanyId, contract.DeletedAt }
                            into companyContracts
                            from cc in companyContracts.DefaultIfEmpty()
                            where cc.Status == ContractStatus.Active
                            select new { company, contract = cc };

            List<GetCompanyResultDTO> list = await joinQuery
                                                      .Select(c => new GetCompanyResultDTO
                                                      {
                                                          CompanyId = c.company.CompanyId,
                                                          Name = c.company.Name,
                                                          Cnpj = c.company.Cnpj,
                                                          Phone = c.company.Phone,
                                                          Email = c.company.Email,
                                                          SocialMedia = c.company.SocialMedia,
                                                          PixKey = c.company.PixKey,
                                                          Contract = c.contract == null ? null : new GetContractResultDTO
                                                          {
                                                              ContractId = c.contract.ContractId,
                                                              Status = c.contract.Status,
                                                              FeeAmount = c.contract.FeeAmount,
                                                              BillingType = c.contract.BillingType,
                                                              BillingPeriod = c.contract.BillingPeriod,
                                                              BillingAnchorDay = c.contract.BillingAnchorDay,
                                                              BillingAnchorWeekStart = c.contract.BillingAnchorWeekStart,                                                              
                                                          }
                                                      })
                                                      .Skip(queryCompaniesDTO.Offset)
                                                      .Take(queryCompaniesDTO.Limit)
                                                      .ToListAsync(cancellationToken);

            GetItemsQueryResultDTO<GetCompanyResultDTO> result = new()
            {
                Limit = queryCompaniesDTO.Limit,
                Offset = queryCompaniesDTO.Offset,
                Results = list,
                TotalItems = await joinQuery.CountAsync(cancellationToken)
            };

            return Result<GetItemsQueryResultDTO<GetCompanyResultDTO>>.Success("Empresas obtidas com sucesso", result);
        }
        catch (Exception ex)
        {
            return Result<GetItemsQueryResultDTO<GetCompanyResultDTO>>.Failure($"Erro interno ao consultar empresas: {ex.Message}", ResultErrorType.BusinessError);
        }
    }

    private static IQueryable<Company> ApplySorting(IQueryable<Company> query, GetItemsQueryDTO getItemsQuery)
    {
        string? sortBy = getItemsQuery.SortBy?.ToLower();
        bool isDescending = getItemsQuery.SortDirection == System.ComponentModel.ListSortDirection.Descending;

        query = sortBy switch
        {
            "name" => isDescending ? query.OrderByDescending(c => c.Name) : query.OrderBy(u => u.Name),
            "cnpj" => isDescending ? query.OrderByDescending(c => c.Cnpj) : query.OrderBy(u => u.Cnpj),
            "date" => isDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(u => u.CreatedAt),
            _ or "companyid" => isDescending ? query.OrderByDescending(c => c.CompanyId) : query.OrderBy(c => c.CompanyId),
        };

        return query;
    }
}