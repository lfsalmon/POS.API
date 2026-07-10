using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class RoleDto : GenericDto
{
    [Required(ErrorMessage = "El nombre del rol es requerido")]
    [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
    public string? Name { get; set; }

    [StringLength(200, ErrorMessage = "La descripción no puede exceder 200 caracteres")]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public List<PermissionDto> Permissions { get; set; } = [];
}
