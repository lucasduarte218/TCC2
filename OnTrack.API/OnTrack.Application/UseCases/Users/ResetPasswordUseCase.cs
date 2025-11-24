using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Interfaces.UseCases.Users;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.UseCases.Users;

public class ResetPasswordUseCase(IDataContext dataContext,
                               IPasswordHasher<User> passwordHasher) : IResetPasswordUseCase
{
    public async Task<Result<ResetPasswordResultDTO>> ExecuteAsync(ResetPasswordDTO resetPasswordDTO, CancellationToken cancellationToken)
    {
        // Validate passwords match
        if (resetPasswordDTO.NewPassword != resetPasswordDTO.ConfirmPassword)
        {
            return Result<ResetPasswordResultDTO>.Failure("As senhas não coincidem", ResultErrorType.BusinessError);
        }

        // Validate password complexity (optional)
        if (resetPasswordDTO.NewPassword.Length < 4)
        {
            return Result<ResetPasswordResultDTO>.Failure("A senha deve ter pelo menos 4 caracteres", ResultErrorType.BusinessError);
        }

        IDataSet<User> userRepository = dataContext.Get<User>();
        IDataSet<UserToken> userTokenRepository = dataContext.Get<UserToken>();

        // Find user
        User? user = await userRepository.Where(u => u.DeletedAt == null)
                                         .Where(u => u.Username == resetPasswordDTO.Username)
                                         .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            return Result<ResetPasswordResultDTO>.Failure($"Usuário '{resetPasswordDTO.Username}' não encontrado", ResultErrorType.NotFound);
        }

        // Find valid token
        UserToken? userToken = await userTokenRepository.Where(ut => ut.Token == resetPasswordDTO.Token)
                                                        .Where(ut => ut.Type == TokenType.AccountActivation || ut.Type == TokenType.PasswordReset)
                                                        .Where(ut => ut.ExpiresAt > DateTime.UtcNow)
                                                        .Where(ut => ut.UsedAt == null)
                                                        .Where(ut => ut.UserId == user.UserId)
                                                        .FirstOrDefaultAsync(cancellationToken);

        if (userToken == null)
        {
            return Result<ResetPasswordResultDTO>.Failure("Token inválido ou expirado", ResultErrorType.BusinessError);
        }

        // Update password and mark token as used
        user.PasswordHash = passwordHasher.HashPassword(user, resetPasswordDTO.NewPassword);
        user.Status = UserStatus.Active;
        userToken.UsedAt = DateTime.UtcNow;

        // Save changes
        await dataContext.SaveChangesAsync(cancellationToken);

        return Result<ResetPasswordResultDTO>.Success("Senha redefinida com sucesso",
            new ResetPasswordResultDTO
            {
                Username = user.Username,
                Status = user.Status
            });

    }
}