using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Users;

namespace OnTrack.Application.Interfaces.UseCases.Users;

public interface IResetPasswordUseCase
{
    Task<Result<ResetPasswordResultDTO>> ExecuteAsync(ResetPasswordDTO resetPasswordDTO, CancellationToken cancellationToken);
}