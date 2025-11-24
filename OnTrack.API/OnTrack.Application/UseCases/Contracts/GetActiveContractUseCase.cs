using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Contracts;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Contracts;

public class GetActiveContractUseCase(IDataContext dataContext, IUserContextService userContextService) : IGetActiveContractUseCase
{
    public async Task<Result<GetContractResultDTO>> ExecuteAsync(long companyId, CancellationToken cancellationToken)
    {
        try
        {
            UserContext userContext = userContextService.GetUserContext();

            if (userContext.Type == UserType.Merchant && userContext.CompanyId != companyId)
                return Result<GetContractResultDTO>.Failure("Usuário não autorizado a visualizar contratos desta empresa", ResultErrorType.Unauthorized);

            GetContractResultDTO? contract = await dataContext.Get<Contract>()
                                                              .Where(c => c.DeletedAt == null)
                                                              .Where(c => c.CompanyId == companyId)
                                                              .Where(c => c.Status == ContractStatus.Active)
                                                              .AsNoTracking()
                                                              .Select(c => new GetContractResultDTO()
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
                                                              .FirstOrDefaultAsync(cancellationToken);

            if (contract is null)
                return Result<GetContractResultDTO>.Failure("Contrato ativo não encontrado", ResultErrorType.NotFound);

            return Result<GetContractResultDTO>.Success("Contrato obtido com sucesso", contract);
        }
        catch (Exception ex)
        {
            return Result<GetContractResultDTO>.Failure($"Erro interno ao buscar contrato: {ex.Message}", ResultErrorType.BusinessError);
        }
    }
}