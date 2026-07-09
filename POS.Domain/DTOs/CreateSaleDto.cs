using POS.Domain.Models;
using POS.Domain.Models.enums;

namespace POS.Domain.DTOs;

public class CreateSaleDto
{
    public SaleStatus Status { get; set; }
    public string? PaymentMethod { get; set; }
    public List<CreateSaleDetailDto> Details { get; set; } = [];
}

public class CreateSaleDetailDto
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public int Orden { get; set; }
}
