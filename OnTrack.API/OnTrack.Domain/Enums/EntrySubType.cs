namespace OnTrack.Domain.Enums;

public enum EntrySubType
{
    OrderCharge = 0,        // Cobrança de pedido (contrato por entrega)
    ContractCharge = 1,     // Cobrança de contrato (mensal, semanal, diário)
    InvoicePayment = 2,     // Pagamento de fatura
    Adjustment = 3,         // Ajustes manuais
    Discount = 4,           // Desconto concedido  
    Fees = 5,               // Juros ou multa
    Refund = 6,             // Estorno
    Overpayment = 7,        // Crédito por pagamento em excesso
    OutstandingBalance = 8  // Saldo devedor
}