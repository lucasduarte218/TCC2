using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Extensions;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.UseCases.DeliveryWindows;

public class CreateDeliveryWindowUseCase(IDataContext dataContext) : ICreateDeliveryWindowUseCase
{
    public async Task<Result<CreateDeliveryWindowResultDTO>> ExecuteAsync(CreateDeliveryWindowDTO createDeliveryWindowDTO, CancellationToken cancellationToken)
    {
        User? user = await dataContext.Get<User>()
                                      .Where(u => u.Username == createDeliveryWindowDTO.CourierUsername && u.DeletedAt == null)
                                      .Where(u => u.Type == UserType.Courier)
                                      .AsNoTracking()
                                      .Select(u => new User
                                      {
                                          UserId = u.UserId,
                                          Name = u.Name,
                                          Type = u.Type,
                                      })
                                      .FirstOrDefaultAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(createDeliveryWindowDTO.CourierUsername) && user is null)
        {
            return Result<CreateDeliveryWindowResultDTO>.Failure($"Entregador '{createDeliveryWindowDTO.CourierUsername}' não encontrado.", ResultErrorType.NotFound);
        }

        DeliveryWindow deliveryWindow = new()
        {
            Description = createDeliveryWindowDTO.Description.SafeTrimAndTruncateOrEmpty(100),
            CourierUserId = user?.UserId,
            Status = DeliveryWindowStatus.Created,
        };

        await dataContext.Get<DeliveryWindow>().AddAsync(deliveryWindow, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        return Result<CreateDeliveryWindowResultDTO>.Success(
            "Rota criada com sucesso",
            new CreateDeliveryWindowResultDTO
            {
                Description = deliveryWindow.Description,
                Courier = user is not null ? new GetUserResultDTO
                {
                    Name = user.Name,
                    Type = user.Type,
                    Username = createDeliveryWindowDTO.CourierUsername!
                } : null
            });
    }
}