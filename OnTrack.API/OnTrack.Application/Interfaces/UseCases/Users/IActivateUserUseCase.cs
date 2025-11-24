using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Users;

namespace OnTrack.Application.Interfaces.UseCases.Users;

public interface IActivateUserUseCase
{
    Task<Result<ActivateUserResultDTO>> ExecuteAsync(ActivateUserDTO activateUserDTO, CancellationToken cancellationToken);
}