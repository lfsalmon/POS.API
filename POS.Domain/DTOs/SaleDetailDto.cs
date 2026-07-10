using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class SaleDetailDto : GenericDto
{
    public Guid SaleId { get; set; }
    
    public int Orden { get; set; }
    [Required(ErrorMessage = "El producto es requerido")]
    public Guid ProductId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio unitario no puede ser negativo")]
    public decimal UnitPrice { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El subtotal no puede ser negativo")]
    public decimal Subtotal { get; set; }
}
