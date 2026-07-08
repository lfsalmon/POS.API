using POS.Domain.Models.enums;
using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class TableDto : GenericDto
{
    [Required(ErrorMessage = "El nombre de la mesa es requerido")]
    [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
    public string Name { get; set; }

    [Required(ErrorMessage = "El código de la mesa es requerido")]
    [StringLength(10, ErrorMessage = "El código no puede exceder 10 caracteres")]
    public string Code { get; set; }

    public decimal X { get; set; }
    public decimal Y { get; set; }
    public TableType TableType { get; set; }
    public TableStatus TableStatus { get; set; }
    public List<SaleDto>? Sales { get; set; }
}
