using OnTrack.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Orders.Requests;

public class CreateOrderPaymentRequest
{
    [Required]
    public required PaymentMethod Method { get; set; }
    [Required]
    public required decimal Amount { get; set; }
    [Required]
    public required int Installments { get; set; } = 1;
}