using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Payments;

public record PaymentDTO
{
    public PaymentStatus? Status { get; set; }
    public PaymentMethod? Method { get; set; }
    public decimal Amount { get; set; }
    public int Installments { get; set; }
    public string? Comments { get; set; }
}