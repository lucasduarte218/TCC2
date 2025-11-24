using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OnTrack.Application.Entities.Tokens;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Domain.ValueObjects;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OnTrack.Infrastructure.Authentication;

public class JwtTokenWriter(IOptions<JwtSettings> options) : ITokenWriter
{
    private readonly JwtSettings settings = options.Value;

    public AuthenticationInfo Write(UserContext userContext)
    {
        List<Claim> claims =
        [
            new Claim(JwtTokenClaims.JwtId, Guid.NewGuid().ToString()),
            new Claim(JwtTokenClaims.Issuer, settings.Issuer),
            new Claim(JwtTokenClaims.Audience, settings.Audience),
            new Claim(JwtTokenClaims.Subject, userContext.Username),
            new Claim(JwtTokenClaims.Identifier, userContext.UserId.ToString()),
            new Claim(JwtTokenClaims.Name, userContext.Username),
            new Claim(JwtTokenClaims.GivenName, userContext.Name),
            new Claim(JwtTokenClaims.Role, userContext.Type.ToString()),
            new Claim(JwtTokenClaims.Status, userContext.Status.ToString()),
            new Claim(JwtTokenClaims.Company, userContext.CompanyId?.ToString() ?? ""),
        ];

        byte[] key = Encoding.UTF8.GetBytes(settings.Key);
        SymmetricSecurityKey symmetricKey = new(key);

        SigningCredentials signingCredentials = new(symmetricKey, settings.Algorithm);

        JwtSecurityToken token = new(
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(settings.TokenDurationInMinutes),
            signingCredentials: signingCredentials);

        string tokenJwt = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthenticationInfo
        {
            Issuer = token.Issuer,
            JwtId = new Guid(token.Id),
            Audience = string.Join(',', token.Audiences),
            Subject = token.Subject,
            ExpiresAt = token.ValidTo,
            NotBefore = token.ValidFrom,
            IssuedAt = token.IssuedAt,
            UserContext = userContext,
            JwtToken = tokenJwt,
        };
    }
}