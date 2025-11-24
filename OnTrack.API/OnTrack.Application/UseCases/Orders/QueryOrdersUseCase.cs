using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Orders;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Orders;

public class QueryOrdersUseCase(IDataContext dataContext, IUserContextService userContextService) : IQueryOrdersUseCase
{
    public async Task<Result<GetItemsQueryResultDTO<GetOrderResultDTO>>> ExecuteAsync(QueryOrdersDTO queryOrders, CancellationToken cancellationToken)
    {
        var orders = dataContext.Get<Order>();
        var shipments = dataContext.Get<Shipment>();

        UserContext userContext = userContextService.GetUserContext();

        if (!HasUserPermission(userContext))
        {
            return Result<GetItemsQueryResultDTO<GetOrderResultDTO>>.Failure("O usuário não tem permissão para acessar este recurso", ResultErrorType.Unauthorized);
        }

        long? companyId = userContext.CompanyId ?? queryOrders.CompanyId;

        IQueryable<Order> query = orders.Where(o => o.DeletedAt == null)
                                        .AsNoTracking();

        query = ApplyFilters(query, queryOrders, companyId);
        query = ApplySorting(query, queryOrders);

        List<GetOrderResultDTO> results = await (from o in query
                                                 join ps in shipments
                                                    on new { o.OrderId, DeletedAt = (DateTimeOffset?)null, Type = ShipmentType.Pickup }
                                                    equals new { ps.OrderId, ps.DeletedAt, ps.Type }
                                                 join ds in shipments
                                                    on new { o.OrderId, DeletedAt = (DateTimeOffset?)null, Type = ShipmentType.Delivery }
                                                    equals new { ds.OrderId, ds.DeletedAt, ds.Type }
                                                 select
                                                 new GetOrderResultDTO
                                                 {
                                                     OrderId = o.OrderId,
                                                     Description = o.Description,
                                                     Status = o.Status,
                                                     Type = o.Type,
                                                     CustomerName = o.CustomerName,
                                                     Company = o.Company != null ? new Entities.Companies.GetCompanyResultDTO
                                                     {
                                                         CompanyId = o.Company.CompanyId,
                                                         Name = o.Company.Name,
                                                     } : null,
                                                     CreatedAt = o.CreatedAt,
                                                     Pickup = new()
                                                     {
                                                         DeliveryWindowId = ps.DeliveryWindowId,
                                                         Status = ps.Status,
                                                         Type = ShipmentType.Pickup,
                                                         Address = new Entities.Address.AddressDTO
                                                         {
                                                             Latitude = ps.Address.Latitude,
                                                             Longitude = ps.Address.Longitude,                                                             
                                                         }
                                                     },
                                                     Delivery = new()
                                                     {
                                                         DeliveryWindowId = ds.DeliveryWindowId,
                                                         Status = ds.Status,
                                                         Type = ShipmentType.Delivery,
                                                         Address = new Entities.Address.AddressDTO
                                                         {                                                             
                                                             Latitude = ds.Address.Latitude,
                                                             Longitude = ds.Address.Longitude,
                                                         }
                                                     }
                                                 })
                         .Skip(queryOrders.Offset)
                         .Take(queryOrders.Limit)
                         .ToListAsync(cancellationToken);

        GetItemsQueryResultDTO<GetOrderResultDTO> queryResult = new()
        {
            Limit = queryOrders.Limit,
            Offset = queryOrders.Offset,
            Results = results,
            TotalItems = await query.CountAsync(cancellationToken),
        };

        return Result<GetItemsQueryResultDTO<GetOrderResultDTO>>.Success("Orders retrieved successfully.", queryResult);
    }

    private static bool HasUserPermission(UserContext userContext)
    {
        return userContext.Type switch
        {
            UserType.Root or UserType.Admin or UserType.Operator => true,
            _ => false,
        };
    }

    private static IQueryable<Order> ApplyFilters(IQueryable<Order> query, QueryOrdersDTO queryOrders, long? companyId)
    {
        if (companyId is not null)
        {
            query = query.Where(o => o.CompanyId == companyId);
        }

        if (!string.IsNullOrWhiteSpace(queryOrders.QueryTerm))
        {
            query = query.Where(o => o.Description.Contains(queryOrders.QueryTerm) ||
                                     o.CustomerName!.Contains(queryOrders.QueryTerm));
        }

        List<OrderStatus> statuses = [.. queryOrders.Status
                                                     .Where(Enum.IsDefined)
                                                     .Distinct()];

        if (statuses.Count > 0)
        {
            query = query.Where(o => statuses.Contains(o.Status));
        }

        List<OrderType> types = [.. queryOrders.Type
                                               .Where(Enum.IsDefined)
                                               .Distinct()];

        if (types.Count > 0)
        {
            query = query.Where(o => types.Contains(o.Type));
        }

        if (queryOrders.StartDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt.Date >= queryOrders.StartDate.Value.Date);
        }

        if (queryOrders.EndDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt.Date <= queryOrders.EndDate.Value.Date);
        }

        return query;
    }

    private static IQueryable<Order> ApplySorting(IQueryable<Order> query, GetItemsQueryDTO getOrdersDTO)
    {
        string? sortBy = getOrdersDTO.SortBy?.ToLower();
        bool isDescending = getOrdersDTO.SortDirection == System.ComponentModel.ListSortDirection.Descending;

        return sortBy switch
        {
            "customer" => isDescending ? query.OrderByDescending(o => o.CustomerName) : query.OrderBy(o => o.CustomerName),
            "description" => isDescending ? query.OrderByDescending(o => o.Description) : query.OrderBy(o => o.Description),
            "company" => (isDescending ? query.OrderByDescending(o => o.Company.Name) : query.OrderBy(o => o.Company.Name)).ThenBy(o => o.CompanyId),
            "type" => isDescending ? query.OrderByDescending(o => o.Type) : query.OrderBy(o => o.Type),
            "status" => isDescending ? query.OrderByDescending(o => o.Status) : query.OrderBy(o => o.Status),
            "createdat" => isDescending ? query.OrderByDescending(o => o.CreatedAt) : query.OrderBy(o => o.CreatedAt),
            "orderid" or _ => isDescending ? query.OrderByDescending(o => o.OrderId) : query.OrderBy(o => o.OrderId),
        };
    }
}
