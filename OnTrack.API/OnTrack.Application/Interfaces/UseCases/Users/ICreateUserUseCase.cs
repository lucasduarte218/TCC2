using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Users;

namespace OnTrack.Application.Interfaces.UseCases.Users;

public interface ICreateUserUseCase
{
    Task<Result<CreateUserResultDTO>> ExecuteAsync(CreateUserDTO createUserDTO, CancellationToken cancellationToken);
}