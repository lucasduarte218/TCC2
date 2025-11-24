using OnTrack.Application.Entities.Queries;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Orders;

public class QueryOrdersDTO : GetItemsQueryDTO
{
    public long? CompanyId { get; set; }
    public List<OrderStatus> Status { get; set; } = [];
    public List<OrderType> Type { get; set; } = [];
}