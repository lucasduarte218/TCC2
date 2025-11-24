using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface ICreateManualFinancialEntryUseCase
{
    Task<Result<CreateManualFinancialEntryResultDTO>> ExecuteAsync(CreateManualFinancialEntryDTO createManualFinancialEntryDTO, CancellationToken cancellationToken);
}