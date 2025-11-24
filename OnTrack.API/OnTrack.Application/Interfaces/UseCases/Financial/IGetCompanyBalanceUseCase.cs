using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface IGetCompanyBalanceUseCase
{
    Task<Result<QueryCompanyBalanceResultDTO>> ExecuteAsync(long companyId, CancellationToken cancellationToken);
}