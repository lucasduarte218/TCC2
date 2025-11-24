namespace OnTrack.Application.Entities.Financial;

public class CancelInvoiceDTO
{
    public long InvoiceId { get; set; }
    
    public string? Reason { get; set; }
}