namespace OnTrack.Domain.Enums;

public enum OrderStatus
{
    Created = 0,                // Pedido criado
    Confirmed = 1,              // Pedido confirmado
    AwaitingPickup = 2,         // Aguardando coleta
    PickedUp = 3,               // Coletado
    AtWarehouse = 4,            // No galpão da empresa
    InTransitToCustomer = 5,    // Em trânsito para o cliente final
    Delivered = 6,              // Entregue ao cliente final
    Canceled = 7,               // Cancelado
    DeliveryFailed = 8          // Falha na entrega
}