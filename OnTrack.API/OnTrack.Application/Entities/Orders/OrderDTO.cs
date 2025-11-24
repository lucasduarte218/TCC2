using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Payments;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Orders
{
    public record OrderDTO
    {
        public long? OrderId { get; set; }
        public string? Description { get; set; }
        public OrderStatus? Status { get; set; }
        public AddressDTO? Origin { get; set; }
        public AddressDTO? Destination { get; set; }
        public PaymentDTO? Payment { get; set; }
        public CompanyDTO? Company { get; set; }
        public DeliveryWindowDTO? DeliveryWindow { get; set; }
        public string? CustomerName { get; set; }
        public string? Comments { get; set; }
        public DateTimeOffset? CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public DateTimeOffset? DeletedAt { get; set; }
        public int? DeliveryIndex { get; set; }
    }
}
