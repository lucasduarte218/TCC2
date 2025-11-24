using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;

namespace OnTrack.Application.Interfaces.UseCases.Companies;

public interface IGetCompanyUseCase
{
    Task<Result<GetCompanyResultDTO>> ExecuteAsync(long companyId, CancellationToken cancellationToken);
}