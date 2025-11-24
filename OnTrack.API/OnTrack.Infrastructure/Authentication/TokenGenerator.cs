using OnTrack.Application.Interfaces.Authentication;
using System.Security.Cryptography;

namespace OnTrack.Infrastructure.Authentication;

public class RefreshTokenGenerator : IRandomTokenGenerator
{
    private const int TokenSizeInBytes = 32;

    public string GenerateToken()
    {
        byte[] randomBytes = new byte[TokenSizeInBytes];
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }

        string base64 = Convert.ToBase64String(randomBytes);

        string base64Url = base64.Replace("+", "-")
                                 .Replace("/", "_")
                                 .TrimEnd('=');

        return base64Url;
    }
}