using OnTrack.Application.Entities.Tokens;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.Interfaces.Authentication;

public interface ITokenWriter
{
    AuthenticationInfo Write(UserContext userContext);
}