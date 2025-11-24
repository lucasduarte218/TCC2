using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Interfaces.Financial;

public interface IFinancialService
{
    Task<Result<FinancialEntry>> RegisterFinancialEntryAsync(FinancialEntryDTO request, CancellationToken cancellationToken = default);
    Task<Result<FinancialEntry>> UpdateFinancialEntryStatusAsync(long financialEntryId, FinancialEntryStatus newStatus, CancellationToken cancellationToken = default);
}