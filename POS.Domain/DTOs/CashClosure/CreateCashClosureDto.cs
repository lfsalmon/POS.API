using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs.CashClosure;

public class CreateCashClosureDto
{
    [Range(0, double.MaxValue, ErrorMessage = "El efectivo contado no puede ser negativo")]
    public decimal CashCounted { get; set; }

    [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder 500 caracteres")]
    public string? Observations { get; set; }
}
