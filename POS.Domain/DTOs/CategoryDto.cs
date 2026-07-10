using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class CategoryDto : GenericDto
{
    [Required(ErrorMessage = "El nombre de la categoría es requerido")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string? Name { get; set; }

    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public List<ProductDto> Products { get; set; } = [];
}
