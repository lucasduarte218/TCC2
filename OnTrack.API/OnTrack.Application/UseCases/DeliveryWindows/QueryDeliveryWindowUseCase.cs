using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.DeliveryWindows;

public class QueryDeliveryWindowUseCase(IDataContext dataContext, IUserContextService userContextService) : IQueryDeliveryWindowUseCase
{
    public async Task<Result<GetItemsQueryResultDTO<QueryDeliveryWindowsResultDTO>>> ExecuteAsync(QueryDeliveryWindowsDTO queryDeliveryWindowsDTO, CancellationToken cancellationToken)
    {
        IQueryable<DeliveryWindow> query = dataContext.Get<DeliveryWindow>()
                                                      .Where(x => x.DeletedAt == null);

        UserContext userContext = userContextService.GetUserContext();

        switch (userContext.Type)
        {
            case UserType.Courier:
                query = query.Where(x => x.CourierUserId == userContext.UserId);
                break;
            case UserType.Merchant:
                return Result<GetItemsQueryResultDTO<QueryDeliveryWindowsResultDTO>>.Failure(
                    "Usuário não autorizado a consultar janelas de entrega",
                    ResultErrorType.Unauthorized);
        }

        if (queryDeliveryWindowsDTO.DeliveryWindowId is not null)
        {
            query = query.Where(x => x.DeliveryWindowId == queryDeliveryWindowsDTO.DeliveryWindowId);
        }

        if (!string.IsNullOrWhiteSpace(queryDeliveryWindowsDTO.CourierUsername))
        {
            query = query.Where(x => x.Courier.Username == queryDeliveryWindowsDTO.CourierUsername);
        }

        if (queryDeliveryWindowsDTO.StartDate is not null)
        {
            query = query.Where(x => x.CreatedAt >= queryDeliveryWindowsDTO.StartDate);
        }

        if (queryDeliveryWindowsDTO.EndDate is not null)
        {
            query = query.Where(x => x.CreatedAt <= queryDeliveryWindowsDTO.EndDate);
        }

        List<DeliveryWindowStatus> statuses = [.. queryDeliveryWindowsDTO.Status
                                                                     .Where(Enum.IsDefined)
                                                                     .Distinct()];

        if (statuses.Count > 0)
        {
            query = query.Where(c => statuses.Contains(c.Status));
        }

        query = ApplySorting(query, queryDeliveryWindowsDTO);

        List<QueryDeliveryWindowsResultDTO> result = await query
                                                         .Select(dw => new QueryDeliveryWindowsResultDTO()
                                                         {
                                                             DeliveryWindowId = dw.DeliveryWindowId,
                                                             Description = dw.Description,
                                                             Status = dw.Status,
                                                             Shipments = dw.Shipments.Select(s => new GetDeliveryWindowShipmentResultDTO
                                                             {
                                                                 OrderId = s.OrderId,
                                                                 ShipmentId = s.ShipmentId,
                                                                 Status = s.Status,
                                                                 Type = s.Type
                                                             }).ToList(),
                                                             Courier = dw.Courier != null ? new Entities.Users.GetUserResultDTO
                                                             {
                                                                 Name = dw.Courier.Name,
                                                                 Username = dw.Courier.Username
                                                             } : null,
                                                         })
                                                         .Skip(queryDeliveryWindowsDTO.Offset)
                                                         .Take(queryDeliveryWindowsDTO.Limit)
                                                         .ToListAsync(cancellationToken);

        int totalItems = await query.CountAsync(cancellationToken);

        return Result<GetItemsQueryResultDTO<QueryDeliveryWindowsResultDTO>>.Success(
            "Consulta de janelas de entrega realizada com sucesso",
            new GetItemsQueryResultDTO<QueryDeliveryWindowsResultDTO>
            {
                Limit = queryDeliveryWindowsDTO.Limit,
                Offset = queryDeliveryWindowsDTO.Offset,
                Results = result,
                TotalItems = totalItems
            });
    }

    private static IQueryable<DeliveryWindow> ApplySorting(IQueryable<DeliveryWindow> query, GetItemsQueryDTO getItemsQuery)
    {
        string? sortBy = getItemsQuery.SortBy?.ToLower();
        bool isDescending = getItemsQuery.SortDirection == System.ComponentModel.ListSortDirection.Descending;

        query = sortBy switch
        {
            "description" => isDescending ? query.OrderByDescending(dw => dw.Description) : query.OrderBy(dw => dw.Description),
            "status" => isDescending ? query.OrderByDescending(dw => dw.Status) : query.OrderBy(dw => dw.Status),
            "date" => isDescending ? query.OrderByDescending(dw => dw.CreatedAt) : query.OrderBy(dw => dw.CreatedAt),
            _ => query.OrderByDescending(dw => dw.DeliveryWindowId),
        };

        return query;
    }
}