using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;

namespace OnTrack.Application.Interfaces.UseCases.DeliveryWindows;

/// <summary>
/// Use case to get the active (in progress) delivery window for a courier
/// </summary>
public interface IGetActiveDeliveryWindowUseCase
{
    /// <summary>
    /// Gets the active delivery window for a courier
    /// </summary>
    /// <param name="courierUsername">Optional username of the courier. If not provided, will use the authenticated courier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Active delivery window result</returns>
    Task<Result<GetDeliveryWindowResultDTO>> ExecuteAsync(string? courierUsername, CancellationToken cancellationToken);
}