using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Orders;

public class CreateOrderPaymentDTO
{
    public PaymentMethod Method { get; set; }
    public required decimal Amount { get; set; }
    public required int Installments { get; set; }
}