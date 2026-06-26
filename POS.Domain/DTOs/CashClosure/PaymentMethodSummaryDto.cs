namespace POS.Domain.DTOs.CashClosure;

public class PaymentMethodSummaryDto
{
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int Count { get; set; }
    public decimal Percentage { get; set; }
}
