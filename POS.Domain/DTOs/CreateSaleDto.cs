using POS.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class CreateSaleDto
{
    public SaleStatus Status { get; set; }
    public string? PaymentMethod { get; set; }

    [Required(ErrorMessage = "Los detalles de la venta son requeridos")]
    [MinLength(1, ErrorMessage = "Debe agregar al menos un producto")]
    public List<CreateSaleDetailDto> Details { get; set; } = [];
}

public class CreateSaleDetailDto
{
    [Required(ErrorMessage = "El producto es requerido")]
    public Guid ProductId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public decimal Quantity { get; set; }
    public int Orden { get; set; }
}
