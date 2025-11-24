using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;

namespace OnTrack.Domain.Entities;

public class Invoice : AuditableEntityBase
{
    public long InvoiceId { get; set; }
    public long CompanyId { get; set; }
    public Company Company { get; set; }
    public long ContractId { get; set; }
    public Contract Contract { get; set; }
    public decimal TotalAmount { get; set; }
    public InvoiceStatus Status { get; set; }
    public DateTimeOffset DueDate { get; set; }
    public DateTimeOffset PeriodStart { get; set; }
    public DateTimeOffset PeriodEnd { get; set; }
    public string? Notes { get; set; }
    public ICollection<InvoicePayment> Payments { get; set; } = [];
    public ICollection<FinancialEntry> FinancialEntries { get; set; } = [];
    public User? CreatedBy { get; set; }
}