namespace POS.Domain.Models;

public class CashClosurePaymentSummary
{
    public Guid Id { get; set; }
    public Guid CashClosureId { get; set; }
    public CashClosure CashClosure { get; set; } = null!;
    public string PaymentMethod { get; set; } = string.Empty;
    public int TransactionCount { get; set; }
    public decimal TotalAmount { get; set; }
}
