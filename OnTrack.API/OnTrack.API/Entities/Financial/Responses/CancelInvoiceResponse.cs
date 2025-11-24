using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Financial.Responses;

public class CancelInvoiceResponse
{
    public long InvoiceId { get; set; }
    
    public InvoiceStatus PreviousStatus { get; set; }
    
    public DateTimeOffset CancelledAt { get; set; }
    
    public List<QueryFinancialEntriesResponse> RestoredEntries { get; set; } = [];
    
    public int TotalRestoredEntries { get; set; }
}