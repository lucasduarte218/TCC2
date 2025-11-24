using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities.Auth;
using OnTrack.Application.Entities.Tokens;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.Services;

public class AuthService(ITokenWriter tokenWriter,
                         IRandomTokenGenerator randomTokenGenerator,
                         IDataContext dataContext,
                         IPasswordHasher<User> passwordHasher) : IAuthService
{
    public async Task<AuthenticateResultDTO> AuthenticateAsync(AuthenticateDTO authenticateDTO, CancellationToken cancellationToken)
    {
        try
        {
            bool isEmail = authenticateDTO.UsernameOrEmail.Contains('@');

            User user = await dataContext.Get<User>()
                                         .Where(u => isEmail ? u.Email == authenticateDTO.UsernameOrEmail : u.Username == authenticateDTO.UsernameOrEmail)
                                         .Where(u => u.DeletedAt == null)
                                         .Where(u => u.Status == UserStatus.Active)
                                         .Select(u => new User()
                                         {
                                             UserId = u.UserId,
                                             Name = u.Name,
                                             Username = u.Username,
                                             PasswordHash = u.PasswordHash,
                                             Type = u.Type,
                                             Status = u.Status,
                                             CompanyId = u.CompanyId,
                                         })
                                         .AsNoTracking()
                                         .FirstOrDefaultAsync(cancellationToken)
                                         ?? throw new UnauthorizedAccessException();

            PasswordVerificationResult passwordVerificationResult;
            try
            {
                passwordVerificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, authenticateDTO.Password);
            }
            catch
            {
                passwordVerificationResult = PasswordVerificationResult.Failed;
            }

            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException();
            }

            UserContext userContext = new()
            {
                UserId = user.UserId,
                Name = user.Name,
                Username = user.Username,
                Type = user.Type,
                Status = user.Status,
                CompanyId = user.CompanyId,
            };

            AuthenticationInfo authenticationInfo = tokenWriter.Write(userContext);

            RefreshToken refreshToken = new()
            {
                Token = randomTokenGenerator.GenerateToken(),
                ExpiresAt = DateTime.UtcNow.AddDays(15),
                UserId = user.UserId
            };

            await dataContext.Get<RefreshToken>().AddAsync(refreshToken, cancellationToken);

            await dataContext.SaveChangesAsync(cancellationToken);

            AuthenticateResultDTO result = new()
            {
                AccessToken = authenticationInfo.JwtToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = authenticationInfo.ExpiresAt,
                Username = user.Username,
            };

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            throw;
        }
    }

    public async Task<AuthenticateResultDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDTO, CancellationToken cancellationToken)
    {
        try
        {
            RefreshToken currentRefreshToken = await dataContext.Get<RefreshToken>()
                                                                .Where(rt => rt.Token == refreshTokenDTO.RefreshToken)
                                                                .Where(rt => rt.User.Status == UserStatus.Active)
                                                                .Where(rt => rt.ExpiresAt > DateTime.UtcNow)
                                                                .Where(rt => rt.RevokedAt == null)
                                                                .Where(rt => rt.DeletedAt == null)
                                                                .FirstOrDefaultAsync(cancellationToken)
                                                                ?? throw new UnauthorizedAccessException("Token inválido");

            currentRefreshToken.RevokedAt = DateTime.UtcNow;

            await dataContext.SaveChangesAsync(cancellationToken);

            User user = await dataContext.Get<User>()
                                         .Where(u => u.UserId == currentRefreshToken.UserId)
                                         .Where(u => u.DeletedAt == null)
                                         .Select(u => new User()
                                         {
                                             UserId = u.UserId,
                                             Name = u.Name,
                                             Username = u.Username,
                                             PasswordHash = u.PasswordHash,
                                             Type = u.Type,
                                             Status = u.Status,
                                             CompanyId = u.CompanyId,
                                         })
                                         .AsNoTracking()
                                         .FirstOrDefaultAsync(cancellationToken)
                                         ?? throw new UnauthorizedAccessException("Usuário inválido");

            UserContext userContext = new()
            {
                UserId = user.UserId,
                Name = user.Name,
                Username = user.Username,
                Type = user.Type,
                Status = user.Status,
                CompanyId = user.CompanyId,
            };

            AuthenticationInfo authenticationInfo = tokenWriter.Write(userContext);

            RefreshToken refreshToken = new()
            {
                Token = randomTokenGenerator.GenerateToken(),
                ExpiresAt = DateTime.UtcNow.AddDays(15),
                UserId = user.UserId
            };

            await dataContext.Get<RefreshToken>().AddAsync(refreshToken, cancellationToken);

            await dataContext.SaveChangesAsync(cancellationToken);

            AuthenticateResultDTO result = new()
            {
                AccessToken = authenticationInfo.JwtToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = authenticationInfo.ExpiresAt,
                Username = user.Username,
            };

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            throw;
        }
    }

    public Task<RevokeTokenResultDTO> RevokeTokenAsync(RevokeTokenDTO revokeTokenRequestDTO, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}