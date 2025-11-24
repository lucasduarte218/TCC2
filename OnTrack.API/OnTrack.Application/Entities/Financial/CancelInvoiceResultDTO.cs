using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Financial;

public class CancelInvoiceResultDTO
{
    public long InvoiceId { get; set; }
    
    public InvoiceStatus PreviousStatus { get; set; }
    
    public DateTimeOffset CancelledAt { get; set; }
    
    public List<QueryFinancialEntriesResultDTO> RestoredEntries { get; set; } = [];
    
    public int TotalRestoredEntries { get; set; }
}