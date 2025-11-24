namespace OnTrack.Domain.Enums;

public enum ShipmentStatus
{
    Awaiting = 0,   // Aguardando ação
    InProgress = 1,  // Em trânsito
    Completed = 2,  // Concluído (coletado ou entregue)
    Canceled = 3,   // Cancelado
    Failed = 4      // Falha na coleta ou entrega
}
