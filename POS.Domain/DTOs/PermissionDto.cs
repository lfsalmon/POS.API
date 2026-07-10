using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class PermissionDto : GenericDto
{
    [Required(ErrorMessage = "El código del permiso es requerido")]
    [StringLength(100, ErrorMessage = "El código no puede exceder 100 caracteres")]
    public string? Code { get; set; }

    [Required(ErrorMessage = "El nombre del permiso es requerido")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string? Name { get; set; }

    [StringLength(250, ErrorMessage = "La descripción no puede exceder 250 caracteres")]
    public string? Description { get; set; }
}
