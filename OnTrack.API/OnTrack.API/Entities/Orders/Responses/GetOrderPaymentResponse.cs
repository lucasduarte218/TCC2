using OnTrack.API.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Orders.Responses;

public class GetOrderPaymentResponse
{
    public GetOrderResponse? Order { get; set; }
    public decimal Amount { get; set; }
    public int Installments { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public GetUserResponse? CollectedBy { get; set; }
    public DateTimeOffset? CollectedAt { get; set; }
    public string? Comments { get; set; }
}