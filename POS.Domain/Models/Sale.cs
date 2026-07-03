using POS.Domain.Models.enums;

namespace POS.Domain.Models;

public class Sale
{
    public Guid Id { get; set; }
    public int Folio { get; set; }
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public string? PaymentMethod { get; set; }
    public virtual Tables? Table { get; set; }
    public Guid? TableId { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.PENDING;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public ICollection<SaleDetail>? Details { get; set; }
}
