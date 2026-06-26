namespace POS.Domain.DTOs.CashClosure;

public class CashClosurePaymentSummaryDto
{
    public string PaymentMethod { get; set; } = string.Empty;
    public int TransactionCount { get; set; }
    public decimal TotalAmount { get; set; }
}
