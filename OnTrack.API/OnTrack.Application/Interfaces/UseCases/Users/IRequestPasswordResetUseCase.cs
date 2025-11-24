using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Users;

namespace OnTrack.Application.Interfaces.UseCases.Users;

public interface IRequestPasswordResetUseCase
{
    Task<Result<RequestPasswordResetResultDTO>> ExecuteAsync(RequestPasswordResetDTO requestPasswordResetDTO, CancellationToken cancellationToken);
}