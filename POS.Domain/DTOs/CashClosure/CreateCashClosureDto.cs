namespace POS.Domain.DTOs.CashClosure;

public class CreateCashClosureDto
{
    public decimal CashCounted { get; set; }
    public string? Observations { get; set; }
}
