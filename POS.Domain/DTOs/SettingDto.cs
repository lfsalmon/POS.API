using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class SettingDto: GenericDto
{
    [Required(ErrorMessage = "La clave del setting es requerida")]
    [StringLength(100, ErrorMessage = "La clave no puede exceder 100 caracteres")]
    public string? Key { get; set; }

    [Required(ErrorMessage = "El valor del setting es requerido")]
    public string? Value { get; set; }

    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
    public string? Description { get; set; }
}
