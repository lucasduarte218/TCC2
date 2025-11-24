using System.Security.Claims;

namespace OnTrack.Domain.Utils;

public static class ClaimHelper
{
    public static long? GetInt64(this ClaimsPrincipal principal, string claimIdentifier)
    {
        Claim? claim = principal.FindFirst(claimIdentifier);

        return claim is not null && long.TryParse(claim.Value, out long result) ? result : null;
    }

    public static string? GetString(this ClaimsPrincipal principal, string claimIdentifier)
    {
        Claim? claim = principal.FindFirst(claimIdentifier);

        return claim?.Value;
    }
    public static T? GetEnum<T>(this ClaimsPrincipal principal, string claimIdentifier) where T : struct
    {
        Claim? claim = principal.FindFirst(claimIdentifier);

        return claim is not null && Enum.TryParse(claim.Value, true, out T result) ? result : null;
    }
}
