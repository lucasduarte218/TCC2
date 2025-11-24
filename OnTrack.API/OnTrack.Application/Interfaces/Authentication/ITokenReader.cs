using OnTrack.Application.Entities.Tokens;

namespace OnTrack.Application.Interfaces.Authentication;

public interface ITokenReader
{
    AuthenticationInfo Read(string token);
}