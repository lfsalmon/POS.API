namespace POS.Domain.DTOs.CashClosure;

public class CashClosureDashboardDto
{
    public string? UserName { get; set; }
    public string? UserFullName { get; set; }
    public DateTime? LastClosureDate { get; set; }
    public string? TimeSinceLastClosure { get; set; }
    public int SalesCount { get; set; }
    public decimal TotalAmount { get; set; }
    public int PendingSalesCount { get; set; }
    public decimal PendingTotalAmount { get; set; }
    public decimal TotalExpected { get; set; }
    public List<PaymentMethodSummaryDto> PaymentMethods { get; set; } = [];
}
