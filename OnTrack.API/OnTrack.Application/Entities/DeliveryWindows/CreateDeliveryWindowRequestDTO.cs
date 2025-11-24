using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.Person;

namespace OnTrack.Application.Entities.DeliveryWindows
{
    public class CreateDeliveryWindowRequestDTO
    {
        public long? DeliveryWindowId { get; set; }
        public string Description { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public List<OrderDTO> Orders { get; set; }
        public List<OrderDTO> OrdersToRemove { get; set; }
        public long? CourierId { get; set; }
        public bool? IsActive { get; set; }
        public DateTimeOffset? CreatedAt { get; set; }
    }
}
