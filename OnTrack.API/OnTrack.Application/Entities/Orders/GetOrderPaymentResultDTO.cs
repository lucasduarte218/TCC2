using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Orders;

public class GetOrderPaymentResultDTO
{
    public GetOrderResultDTO? Order { get; set; }
    public decimal Amount { get; set; }
    public int Installments { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public GetUserResultDTO? CollectedBy { get; set; }
    public DateTimeOffset? CollectedAt { get; set; }
    public string? Comments { get; set; }
}