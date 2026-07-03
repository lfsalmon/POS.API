using POS.Domain.Models;
using POS.Domain.Models.enums;

namespace POS.Domain.DTOs;

public class SaleDto : GenericDto
{

    public int Folio { get; set; }
    public Guid? UserId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public string? PaymentMethod { get; set; }
    public virtual TableDto? Table { get; set; }
    public Guid? TableID { get; set; }
    public SaleStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public string? RowVersion { get; set; }
    public IEnumerable<SaleDetailDto>? Details { get; set; }
}
