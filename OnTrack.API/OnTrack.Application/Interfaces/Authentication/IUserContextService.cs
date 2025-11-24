using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.Interfaces.Authentication;

public interface IUserContextService
{
    UserContext GetUserContext();
    bool TryGetUserContext(out UserContext? context);
}