namespace POS.Domain.DTOs.CashClosure;

public class CashClosureDto : GenericDto
{
    public int Folio { get; set; }
    public Guid? UserId { get; set; }
    public string? UserName { get; set; }
    public DateTime CreatedDate { get; set; }
    public int TotalSales { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalExpected { get; set; }
    public decimal CashCounted { get; set; }
    public decimal Difference { get; set; }
    public string? Observations { get; set; }
    public List<CashClosurePaymentSummaryDto> PaymentSummaries { get; set; } = [];
}
