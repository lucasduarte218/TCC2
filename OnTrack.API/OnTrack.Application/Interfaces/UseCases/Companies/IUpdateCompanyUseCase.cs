using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;

namespace OnTrack.Application.Interfaces.UseCases.Companies;

public interface IUpdateCompanyUseCase
{
    Task<Result<UpdateCompanyResultDTO>> ExecuteAsync(long companyId, UpdateCompanyDTO updateCompanyDTO, CancellationToken cancellationToken);
}