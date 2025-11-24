namespace OnTrack.Application.Entities.Financial;

public class CreateInvoiceDTO
{
    public required long CompanyId { get; set; }
    public required long ContractId { get; set; }
    public required List<long> FinancialEntryIds { get; set; }
    public required DateTimeOffset DueDate { get; set; }
    public string? Notes { get; set; }
}