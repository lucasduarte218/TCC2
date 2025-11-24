using OnTrack.Application.Entities;

namespace OnTrack.Application.Interfaces.UseCases.Companies;

public interface IDeleteCompanyUseCase
{
    Task<Result> ExecuteAsync(long companyId, CancellationToken cancellationToken);
}