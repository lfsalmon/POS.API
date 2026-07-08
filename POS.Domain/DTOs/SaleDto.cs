using POS.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace POS.Domain.DTOs;

public class SaleDto : GenericDto
{
    public int Folio { get; set; }
    public Guid? UserId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El subtotal no puede ser negativo")]
    public decimal Subtotal { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El impuesto no puede ser negativo")]
    public decimal Tax { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El total no puede ser negativo")]
    public decimal Total { get; set; }

    public string? PaymentMethod { get; set; }
    public virtual TableDto? Table { get; set; }
    public Guid? TableID { get; set; }
    public SaleStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? RowVersion { get; set; }

    [MinLength(1, ErrorMessage = "Debe tener al menos un detalle")]
    public IEnumerable<SaleDetailDto>? Details { get; set; }
}
