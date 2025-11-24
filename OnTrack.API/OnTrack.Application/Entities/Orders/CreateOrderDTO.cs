namespace OnTrack.Application.Entities.Orders;

public abstract class CreateOrderDTO
{
    public virtual required string Description { get; set; }
    public virtual required long CompanyId { get; set; }
    public virtual required long ContractId { get; set; }
    public virtual required string CustomerName { get; set; }
    public virtual required CreateOrderShipmentDTO Pickup { get; set; }
    public virtual required CreateOrderShipmentDTO Delivery { get; set; }
    public virtual required CreateOrderPaymentDTO Payment { get; set; }
    public virtual decimal CustomAmount { get; set; }
}