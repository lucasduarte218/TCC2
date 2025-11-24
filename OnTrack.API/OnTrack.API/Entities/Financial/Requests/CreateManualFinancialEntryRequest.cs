using OnTrack.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Financial.Requests;

public class CreateManualFinancialEntryRequest
{
    [Required]
    public long CompanyId { get; set; }

    [Required]
    public long ContractId { get; set; }

    [Required]
    public EntrySubType SubType { get; set; }
    public EntryType Type { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Amount can have maximum 2 decimal places")]
    public decimal Amount { get; set; }

    [Required]
    [MinLength(4, ErrorMessage = "Description must have at least 4 characters")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessage = "Notes can have maximum 2000 characters")]
    public string? Notes { get; set; }

    [MaxLength(128, ErrorMessage = "ReferenceKey can have maximum 128 characters")]
    public string? ReferenceKey { get; set; }
}