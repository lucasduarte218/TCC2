using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.DeliveryWindows;

public class UpdateDeliveryWindowUseCase(IDataContext dataContext, IUserContextService userContextService) : IUpdateDeliveryWindowUseCase
{
    public async Task<Result<DeliveryWindowDTO>> ExecuteAsync(UpdateDeliveryWindowDTO updateDTO, CancellationToken cancellationToken)
    {
        DeliveryWindow? deliveryWindow = await dataContext.Get<DeliveryWindow>()
                                                          .Where(dw => dw.DeliveryWindowId == updateDTO.DeliveryWindowId)
                                                          .Where(dw => dw.DeletedAt == null)
                                                          .Include(dw => dw.Courier)
                                                          .FirstOrDefaultAsync(cancellationToken);

        if (deliveryWindow is null)
        {
            return Result<DeliveryWindowDTO>.Failure("Rota não encontrada", ResultErrorType.NotFound);
        }

        if (!string.IsNullOrWhiteSpace(updateDTO.Description))
        {
            deliveryWindow.Description = updateDTO.Description;
        }

        if (ShouldUpdateCourier(deliveryWindow, updateDTO.CourierUsername))
        {
            if (!AllowedToUpdateCourier())
            {
                return Result<DeliveryWindowDTO>.Failure("Você não tem permissão para executar essa ação", ResultErrorType.Unauthorized);
            }

            User? newCourier = null;

            if (updateDTO.CourierUsername != "")
            {
                newCourier = await dataContext.Get<User>()
                                                    .Where(u => u.Username == updateDTO.CourierUsername && u.DeletedAt == null)
                                                    .Where(u => u.Type == UserType.Courier)
                                                    .FirstOrDefaultAsync(cancellationToken);

                if (newCourier is null)
                {
                    return Result<DeliveryWindowDTO>.Failure($"Entregador '{updateDTO.CourierUsername}' não encontrado", ResultErrorType.NotFound);
                }
            }

            deliveryWindow.CourierUserId = newCourier?.UserId;
        }

        await dataContext.SaveChangesAsync(cancellationToken);

        return Result<DeliveryWindowDTO>.Success(
            "Rota atualizada com sucesso",
            new DeliveryWindowDTO
            {
                DeliveryWindowId = deliveryWindow.DeliveryWindowId,
                Description = deliveryWindow.Description,
            });
    }

    private static bool ShouldUpdateCourier(DeliveryWindow deliveryWindow, string? newCourierUsername)
    {
        return newCourierUsername != null && deliveryWindow.Courier?.Username != newCourierUsername;
    }

    private bool AllowedToUpdateCourier()
    {
        UserContext userContext = userContextService.GetUserContext();
        return userContext.Type is UserType.Admin or UserType.Root;
    }
}