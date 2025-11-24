using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;

namespace OnTrack.Application.Interfaces.UseCases.Companies;

public interface ICreateCompanyUseCase
{
    Task<Result<CreateCompanyResultDTO>> ExecuteAsync(CreateCompanyDTO createCompanyDTO, CancellationToken cancellationToken);
}