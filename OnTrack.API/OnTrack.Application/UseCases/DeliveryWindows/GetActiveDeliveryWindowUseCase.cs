using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.DeliveryWindows;

public class GetActiveDeliveryWindowUseCase(IDataContext dataContext, IUserContextService userContextService) : IGetActiveDeliveryWindowUseCase
{
    public async Task<Result<GetDeliveryWindowResultDTO>> ExecuteAsync(string? courierUsername, CancellationToken cancellationToken)
    {
        UserContext userContext = userContextService.GetUserContext();

        if (IsAdminOrRoot(userContext))
        {
            if (IsCourierUsernameMissing(courierUsername))
            {
                return Result<GetDeliveryWindowResultDTO>.Failure(
                    "É necessário informar o username do entregador",
                    ResultErrorType.ValidationError);
            }
        }
        else if (userContext.Type == UserType.Courier)
        {
            courierUsername = userContext.Username;
        }
        else
        {
            return Result<GetDeliveryWindowResultDTO>.Failure(
                "Você não tem permissão para consultar janelas de entrega",
                ResultErrorType.Unauthorized);
        }

        var courier = await dataContext.Get<User>()
                                       .AsNoTracking()
                                       .Where(u => u.Username == courierUsername && u.DeletedAt == null)
                                       .Where(u => u.Type == UserType.Courier)
                                       .Select(u => new { u.Username, u.UserId })
                                       .FirstOrDefaultAsync(cancellationToken);

        if (courier is null)
        {
            return Result<GetDeliveryWindowResultDTO>.Failure(
                $"Entregador '{courierUsername}' não encontrado",
                ResultErrorType.NotFound);
        }

        DeliveryWindow? activeDeliveryWindow = await dataContext.Get<DeliveryWindow>()
                                                              .Where(dw => dw.CourierUserId == courier.UserId)
                                                              .Where(dw => dw.Status == DeliveryWindowStatus.InProgress)
                                                              .Where(dw => dw.DeletedAt == null)
                                                              .Include(dw => dw.Courier)
                                                              .Include(dw => dw.Shipments)
                                                                .ThenInclude(s => s.Order)
                                                              .Include(dw => dw.Shipments)
                                                                .ThenInclude(s => s.Address)
                                                              .AsNoTracking()
                                                              .FirstOrDefaultAsync(cancellationToken);

        if (activeDeliveryWindow is null)
        {
            return Result<GetDeliveryWindowResultDTO>.Failure(
                $"Nenhuma janela de entrega em andamento encontrada para o entregador '{courierUsername}'",
                ResultErrorType.NotFound);
        }

        GetDeliveryWindowResultDTO result = new()
        {
            DeliveryWindowId = activeDeliveryWindow.DeliveryWindowId,
            Description = activeDeliveryWindow.Description,
            Status = activeDeliveryWindow.Status,
            CreatedAt = activeDeliveryWindow.CreatedAt,
            UpdatedAt = activeDeliveryWindow.UpdatedAt,
            Courier = activeDeliveryWindow.Courier != null ? new GetUserResultDTO
            {
                Name = activeDeliveryWindow.Courier.Name,
                Username = activeDeliveryWindow.Courier.Username
            } : null,
            Shipments = [.. activeDeliveryWindow.Shipments.Select(s => new GetDetailedShipmentResultDTO
            {
                OrderId = s.OrderId,
                OrderDescription = s.Order?.Description ?? string.Empty,
                ShipmentId = s.ShipmentId,
                Status = s.Status,
                Type = s.Type,
                Comments = s.Comments,
                Address = s.Address != null ? new()
                {
                    Street = s.Address.Street,
                    Number = s.Address.Number,
                    Complement = s.Address.Complement,
                    District = s.Address.District,
                    PostalCode = s.Address.PostalCode,
                    Reference = s.Address.Reference,
                    City = s.Address.City,
                    State = s.Address.State,
                } : null,
                ScheduledAt = s.ScheduledAt,
            })]
        };

        return Result<GetDeliveryWindowResultDTO>.Success(
            "Rota ativa encontrada com sucesso",
            result);
    }

    private static bool IsQueryingOtherCourier(string? courierUsername, UserContext userContext)
    {
        return courierUsername is not null && courierUsername != userContext.Username;
    }

    private static bool IsAdminOrRoot(UserContext userContext)
    {
        return userContext.Type is UserType.Admin or UserType.Root;
    }

    private static bool IsCourierUsernameMissing(string? courierUsername)
    {
        return courierUsername is null;
    }
}