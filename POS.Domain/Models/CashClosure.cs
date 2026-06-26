namespace POS.Domain.Models;

public class CashClosure
{
    public Guid Id { get; set; }
    public int Folio { get; set; }
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public int TotalSales { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalExpected { get; set; }
    public decimal CashCounted { get; set; }
    public decimal Difference { get; set; }
    public string? Observations { get; set; }
    public ICollection<CashClosurePaymentSummary> PaymentSummaries { get; set; } = [];
}
