using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Orders.Requests;

public class CreateStandardOrderRequest
{
    [Required]
    public required string Description { get; set; }
    [Required]
    public required long CompanyId { get; set; }
    [Required]
    public required string CustomerName { get; set; }
    [Required]
    public required long ContractId { get; set; }
    public required CreateOrderShipmentRequest Pickup { get; set; }
    public required CreateOrderShipmentRequest Delivery { get; set; }
    public required CreateOrderPaymentRequest Payment { get; set; }
    public decimal? CustomAmount { get; set; }
}