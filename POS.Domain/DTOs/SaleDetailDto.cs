namespace POS.Domain.DTOs;

public class SaleDetailDto : GenericDto
{
    public Guid SaleId { get; set; }
    public int Orden { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}
