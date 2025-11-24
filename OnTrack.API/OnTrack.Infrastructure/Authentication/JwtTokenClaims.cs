namespace OnTrack.Infrastructure.Authentication;

public static class JwtTokenClaims
{
    public const string JwtId = "jti";
    public const string Issuer = "iss";
    public const string Subject = "sub";
    public const string Audience = "aud";
    public const string Expiration = "exp";

    public const string Identifier = "id";
    public const string Name = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";
    public const string GivenName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname";
    public const string Role = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
    public const string Status = "status";
    public const string Company = "companyId";
}