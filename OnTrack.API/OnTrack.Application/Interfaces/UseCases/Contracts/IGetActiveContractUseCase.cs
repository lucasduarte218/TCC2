using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Contracts;

namespace OnTrack.Application.Interfaces.UseCases.Contracts;

public interface IGetActiveContractUseCase
{
    Task<Result<GetContractResultDTO>> ExecuteAsync(long companyId, CancellationToken cancellationToken);
}