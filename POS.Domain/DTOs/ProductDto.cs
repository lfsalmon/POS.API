using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class ProductDto : GenericDto
{
    [Required(ErrorMessage = "El código del producto es requerido")]
    [StringLength(50, ErrorMessage = "El código no puede exceder 50 caracteres")]
    public string? Code { get; set; }

    [Required(ErrorMessage = "El nombre del producto es requerido")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string? Name { get; set; }

    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
    public string? Description { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El costo no puede ser negativo")]
    public decimal Cost { get; set; }

    public Guid? CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
}
