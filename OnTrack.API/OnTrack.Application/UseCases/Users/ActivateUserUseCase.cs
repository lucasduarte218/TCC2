using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Interfaces.UseCases.Users;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.UseCases.Users;

public class ActivateUserUseCase(IDataContext dataContext,
                                IPasswordHasher<User> passwordHasher) : IActivateUserUseCase
{
    public async Task<Result<ActivateUserResultDTO>> ExecuteAsync(ActivateUserDTO activateUserDTO, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(activateUserDTO.Username))
            return Result<ActivateUserResultDTO>.Failure("O nome de usuário é obrigatório", ResultErrorType.BusinessError);

        if (string.IsNullOrWhiteSpace(activateUserDTO.Token))
            return Result<ActivateUserResultDTO>.Failure("O token é obrigatório", ResultErrorType.BusinessError);

        if (string.IsNullOrWhiteSpace(activateUserDTO.Password))
            return Result<ActivateUserResultDTO>.Failure("A senha é obrigatória", ResultErrorType.BusinessError);

        IDataSet<User> userRepository = dataContext.Get<User>();
        IDataSet<UserToken> userTokenRepository = dataContext.Get<UserToken>();

        User? user = await userRepository.Where(u => u.DeletedAt == null)
                                        .Where(u => u.Status == UserStatus.WaitingActivation)
                                        .Where(u => u.Username == activateUserDTO.Username)
                                        .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
            return Result<ActivateUserResultDTO>.Failure("Usuário não encontrado ou não está aguardando ativação", ResultErrorType.NotFound);

        UserToken? userToken = await userTokenRepository.Where(ut => ut.Token == activateUserDTO.Token)
                                                       .Where(ut => ut.Type == TokenType.AccountActivation)
                                                       .Where(ut => ut.ExpiresAt > DateTime.UtcNow)
                                                       .Where(ut => ut.UsedAt == null)
                                                       .Where(ut => ut.UserId == user.UserId)
                                                       .FirstOrDefaultAsync(cancellationToken);

        if (userToken == null)
            return Result<ActivateUserResultDTO>.Failure("Token inválido ou expirado", ResultErrorType.BusinessError);

        user.Status = UserStatus.Active;
        user.PasswordHash = passwordHasher.HashPassword(user, activateUserDTO.Password);
        userToken.UsedAt = DateTime.UtcNow;

        await dataContext.SaveChangesAsync(cancellationToken);

        return Result<ActivateUserResultDTO>.Success("Usuário ativado com sucesso",
            new ActivateUserResultDTO
            {
                Status = UserStatus.Active,
                User = new GetUserResultDTO
                {
                    Name = user.Name,
                    Email = user.Email,
                    Type = user.Type,
                    Username = user.Username,
                    Phone = user.Phone,
                    Status = user.Status
                }
            });
    }
}