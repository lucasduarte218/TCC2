using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;
using System.Globalization;


namespace OnTrack.Infrastructure.Exporting.PDF;

public static class PresentationExtensions
{
    private static readonly CultureInfo PtBr = new("pt-BR");
    public static string AsBRL(this decimal value) => string.Format(PtBr, "{0:C}", value);
    public static string AsDate(this DateTimeOffset dt) => dt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
    public static string AsDateOnly(this DateTimeOffset dt) => dt.ToLocalTime().ToString("dd/MM/yyyy");

    public static string ToFriendly(this InvoiceStatus invoiceStatus)
    {
        return invoiceStatus switch
        {
            InvoiceStatus.Draft => "Rascunho",
            InvoiceStatus.Open => "Aberta",
            InvoiceStatus.Paid => "Pago",
            InvoiceStatus.Overdue => "Atrasada",
            InvoiceStatus.Cancelled => "Cancelada",
            _ => throw new InvalidOperationException("Status não reconhecido"),
        };
    }

    public static string ToFriendly(this EntrySubType entrySubType)
    {
        return entrySubType switch
        {
            EntrySubType.OrderCharge => "Cobrança de pedido",
            EntrySubType.ContractCharge => "Cobrança de contrato",
            EntrySubType.InvoicePayment => "Pagamento de fatura",
            EntrySubType.Adjustment => "Ajuste manual",
            EntrySubType.Discount => "Desconto",
            EntrySubType.Fees => "Taxas/Juros",
            EntrySubType.Refund => "Reembolso",
            EntrySubType.Overpayment => "Pagamento em excesso",
            EntrySubType.OutstandingBalance => "Saldo passado pendente",
            _ => throw new InvalidOperationException("Subtype não reconhecido"),
        };
    }

    public static string ToFriendly(this EntryType entryType)
    {
        return entryType switch
        {
            EntryType.Credit => "Crédito",
            EntryType.Debit => "Débito",
            _ => throw new InvalidOperationException("Tipo não reconhecido"),
        };
    }

    public static string ToFriendly(this PaymentMethod paymentMethod)
    {
        return paymentMethod switch
        {
            PaymentMethod.Credit => "Cartão de Crédito",
            PaymentMethod.Debit => "Cartão de débito",
            PaymentMethod.Pix => "Pix",
            PaymentMethod.Cash => "Dinheiro",
            _ => throw new InvalidOperationException("Método de pagamento não reconhecido"),
        };
    }

    public static string ToFriendly(this Address? address)
    {
        if (address == null)
            return string.Empty;
        List<string> parts = [];
        if (!string.IsNullOrWhiteSpace(address.Street))
        {
            string streetPart = address.Street!;
            if (!string.IsNullOrWhiteSpace(address.Number))
                streetPart += $", {address.Number}";
            parts.Add(streetPart);
        }
        if (!string.IsNullOrWhiteSpace(address.District))
            parts.Add(address.District!);
        if (!string.IsNullOrWhiteSpace(address.City))
            parts.Add(address.City!);
        if (!string.IsNullOrWhiteSpace(address.State))
            parts.Add(address.State!);
        if (!string.IsNullOrWhiteSpace(address.PostalCode))
            parts.Add(address.PostalCode!);
        return string.Join(" - ", parts);
    }
}

