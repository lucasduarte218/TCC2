using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Financial.Requests;

public class CreateInvoiceRequest
{
    [Required]
    public long CompanyId { get; set; }

    [Required]
    public long ContractId { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Deve ser informado pelo menos uma entrada financeira")]
    public List<long> FinancialEntryIds { get; set; } = [];

    [Required]
    public DateTimeOffset DueDate { get; set; }

    public string? Notes { get; set; }
}