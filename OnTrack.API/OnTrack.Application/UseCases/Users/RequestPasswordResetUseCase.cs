using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Interfaces.Messaging;
using OnTrack.Application.Interfaces.UseCases.Users;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using System.Diagnostics;

namespace OnTrack.Application.UseCases.Users;

public class RequestPasswordResetUseCase(IDataContext dataContext, IUserEmailService userEmailService) : IRequestPasswordResetUseCase
{
    public async Task<Result<RequestPasswordResetResultDTO>> ExecuteAsync(RequestPasswordResetDTO requestPasswordResetDTO, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(requestPasswordResetDTO.Username))
        {
            return Result<RequestPasswordResetResultDTO>.Success("Se o usuário existir, um e-mail de redefinição de senha será enviado.",
                new RequestPasswordResetResultDTO
                {
                    Message = "Se o usuário existir, um e-mail de redefinição de senha será enviado."
                });
        }

        IDataSet<User> userRepository = dataContext.Get<User>();
        IDataSet<UserToken> userTokenRepository = dataContext.Get<UserToken>();

        string username = requestPasswordResetDTO.Username.Trim().ToLower();

        User? user = await userRepository.Where(u => u.DeletedAt == null)
                                         .Where(u => u.Username == username)
                                         .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return Result<RequestPasswordResetResultDTO>.Success("Se o usuário existir, um e-mail de redefinição de senha será enviado.",
                new RequestPasswordResetResultDTO
                {
                    Message = "Se o usuário existir, um e-mail de redefinição de senha será enviado."
                });
        }

        var existingTokens = await userTokenRepository.Where(ut => ut.UserId == user.UserId)
                                                      .Where(ut => ut.Type == TokenType.PasswordReset)
                                                      .Where(ut => ut.UsedAt == null)
                                                      .Where(ut => ut.RevokedAt == null)
                                                      .Where(ut => ut.ExpiresAt > DateTime.UtcNow)
                                                      .ToListAsync(cancellationToken);

        foreach (UserToken? token in existingTokens)
        {
            token.RevokedAt = DateTime.UtcNow;
        }

        try
        {
            await userEmailService.SendPasswordResetEmailAsync(user, user.Email, cancellationToken);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }

        await dataContext.SaveChangesAsync(cancellationToken);

        return Result<RequestPasswordResetResultDTO>.Success("Se o usuário existir, um e-mail de redefinição de senha será enviado.",
            new RequestPasswordResetResultDTO
            {
                Message = "Se o usuário existir, um e-mail de redefinição de senha será enviado."
            });
    }
}