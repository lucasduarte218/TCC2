using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Queries;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Services;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.Services;

public class DeliveryWindowService(IDataContext dataContext, IUserContextService userContextService) : IDeliveryWindowService
{
    //public async Task<CreateDeliveryWindowResultDTO> CreateAsync(CreateDeliveryWindowRequestDTO createDeliveryWindowRequestDTO, CancellationToken cancellationToken)
    //{
    //    DeliveryWindow deliveryWindow = new DeliveryWindow
    //    {
    //        Description = createDeliveryWindowRequestDTO.Description,
    //        Status = DeliveryWindowStatus.Created,
    //        Courier = createDeliveryWindowRequestDTO.Courier
    //    };

    //    using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

    //    try
    //    {
    //        IDataSet<DeliveryWindow> contractRepository = dataContext.Get<DeliveryWindow>();

    //        await dataContext.Get<DeliveryWindow>().AddAsync(deliveryWindow, cancellationToken);

    //        await dataContext.SaveChangesAsync(cancellationToken);

    //        await transaction.CommitAsync(cancellationToken);

    //        DeliveryWindowCreateResponseDTO response = deliveryWindow.MapperToCreateResponseDTO();

    //        response.DeliveryWindowId = deliveryWindow.DeliveryWindowId;

    //        return response;
    //    }
    //    catch (Exception)
    //    {
    //        await transaction.RollbackAsync(cancellationToken);
    //        throw;
    //    }
    //}

    public async Task<QueryDeliveryWindowsResultDTO> GetAsync(long id, CancellationToken cancellationToken)
    {
        IDataSet<DeliveryWindow> deliveryWindowRepository = dataContext.Get<DeliveryWindow>();


        DeliveryWindow result = await dataContext.Get<DeliveryWindow>()
                                                 .Where(dw => dw.DeliveryWindowId == id && dw.DeletedAt == null)
                                                 .Include(dw => dw.Shipments)
                                                 .AsNoTracking()
                                                 .FirstOrDefaultAsync(cancellationToken)
                                                 ?? throw new Exception($"Não foi possível encontrar uma rota com Id '{id}'");

        return new QueryDeliveryWindowsResultDTO()
        {
            DeliveryWindowId = result.DeliveryWindowId,
            Description = result.Description,
            Status = result.Status,
            Shipments = result.Shipments.Select(s => new GetDeliveryWindowShipmentResultDTO
            {
                ShipmentId = s.ShipmentId,
                OrderId = s.OrderId,
                Status = s.Status,
                Type = s.Type,
            }).ToList()
        };
    }

    public async Task<GetItemsQueryResultDTO<QueryDeliveryWindowsResultDTO>> QueryAsync(QueryDeliveryWindowsDTO queryDeliveryWindowsDTO, CancellationToken cancellationToken)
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
                throw new UnauthorizedAccessException();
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

        List<DeliveryWindowStatus> statuses = queryDeliveryWindowsDTO.Status
                                                                     .Where(Enum.IsDefined)
                                                                     .Distinct()
                                                                     .ToList();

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
                                                             }).ToList()
                                                         })
                                                         .Skip(queryDeliveryWindowsDTO.Offset)
                                                         .Take(queryDeliveryWindowsDTO.Limit)
                                                         .ToListAsync(cancellationToken: cancellationToken);


        return new GetItemsQueryResultDTO<QueryDeliveryWindowsResultDTO>
        {
            Limit = queryDeliveryWindowsDTO.Limit,
            Offset = queryDeliveryWindowsDTO.Offset,
            Results = result,
            TotalItems = await query.CountAsync(cancellationToken)
        };
    }

    //public async Task<DeliveryWindowStartResponseDTO> StartAsync(long id, CancellationToken cancellationToken)
    //{
    //    await GetAsync(id, cancellationToken);

    //    return null;

    //}

    //public async Task UpdateAsync(DeliveryWindowUpdateRequestDTO deliveryWindowUpdateRequestDTO, CancellationToken cancellationToken)
    //{
    //    DeliveryWindow deliveryWindow = await dataContext.Get<DeliveryWindow>()
    //                                         .Where(d => d.DeliveryWindowId == deliveryWindowUpdateRequestDTO.Id && d.DeletedAt == null)
    //                                         .FirstOrDefaultAsync(cancellationToken: cancellationToken) ?? throw new Exception($"Não foi possível encontrar uma rota com Id '{deliveryWindowUpdateRequestDTO.Id}'");

    //    using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

    //    try
    //    {
    //        deliveryWindow.Description = deliveryWindowUpdateRequestDTO.Description;

    //        await dataContext.SaveChangesAsync(cancellationToken);

    //        await transaction.CommitAsync(cancellationToken);

    //    }
    //    catch (Exception)
    //    {
    //        await transaction.RollbackAsync(cancellationToken);
    //        throw;
    //    }
    //}

    public async Task DeleteAsync(long deliveryWindowId, CancellationToken cancellationToken)
    {
        DeliveryWindow deliveryWindow = await dataContext.Get<DeliveryWindow>()
                                                         .Where(dw => dw.DeliveryWindowId == deliveryWindowId)
                                                         .Where(dw => dw.DeletedAt == null)
                                                         .FirstOrDefaultAsync(cancellationToken)
                                                         ?? throw new Exception();

        dataContext.Get<DeliveryWindow>().Remove(deliveryWindow);

        await dataContext.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<DeliveryWindow> ApplySorting(IQueryable<DeliveryWindow> query, GetItemsQueryDTO getItemsQuery)
    {
        string? sortBy = getItemsQuery.SortBy?.ToLower();
        bool isDescending = getItemsQuery.SortDirection == System.ComponentModel.ListSortDirection.Descending;

        query = sortBy switch
        {
            "description" => isDescending ? query.OrderByDescending(c => c.Description) : query.OrderBy(u => u.Description),
            "status" => isDescending ? query.OrderByDescending(c => c.Status) : query.OrderBy(u => u.Status),
            "date" => isDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(u => u.CreatedAt),
            _ => query.OrderByDescending(c => c.DeliveryWindowId),
        };

        return query;
    }

    public async Task CreateAsync(CreateDeliveryWindowRequestDTO createDeliveryWindowRequestDTO, CancellationToken cancellationToken)
    {
        DeliveryWindow deliveryWindow = new DeliveryWindow
        {
            Description = createDeliveryWindowRequestDTO.Description,
            Status = DeliveryWindowStatus.Created,
            CourierUserId = createDeliveryWindowRequestDTO.CourierId
        };

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            IDataSet<DeliveryWindow> deliveryWindowRepository = dataContext.Get<DeliveryWindow>();
            await deliveryWindowRepository.AddAsync(deliveryWindow, cancellationToken);

            await dataContext.SaveChangesAsync(cancellationToken); // Necessário para gerar o ID

            // Pegar o ID já gerado
            long deliveryWindowId = deliveryWindow.DeliveryWindowId;

            // Juntar todos os ordersId
            List<long> allOrdersId = createDeliveryWindowRequestDTO.Orders
                .Where(o => o.OrderId.HasValue)
                .Select(o => o.OrderId!.Value)
                .ToList();

            List<Order> orders = await dataContext.Get<Order>()
                .Where(o => allOrdersId.Contains(o.OrderId))
                .ToListAsync(cancellationToken);

            foreach (Order? order in orders)
            {
                order.DeliveryWindowId = deliveryWindow.DeliveryWindowId;
                dataContext.Get<Order>().Update(order);
            }

            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

}
