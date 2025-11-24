using OnTrack.Domain.Entities;

namespace OnTrack.Application.Interfaces.Messaging;

public interface IUserEmailService
{
    Task SendActivationEmailAsync(User user, string recipient, CancellationToken cancellationToken = default);
    Task SendPasswordResetEmailAsync(User user, string recipient, CancellationToken cancellationToken = default);
}