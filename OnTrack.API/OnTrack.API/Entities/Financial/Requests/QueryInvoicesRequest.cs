using Microsoft.AspNetCore.Mvc;

namespace OnTrack.API.Entities.Financial.Requests;

public class QueryInvoicesRequest : ApiCollectionRequest
{
    public long? CompanyId { get; set; }
    public long? ContractId { get; set; }
    public long? InvoiceId { get; set; }

    [FromQuery(Name = "status")]
    public string? Statuses { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public DateTimeOffset? DueDateStart { get; set; }
    public DateTimeOffset? DueDateEnd { get; set; }
    public DateTimeOffset? PeriodStart { get; set; }
    public DateTimeOffset? PeriodEnd { get; set; }
    public bool IncludePaidInvoices { get; set; } = true;
    public bool IncludeOverdueOnly { get; set; } = false;
}