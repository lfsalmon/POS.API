using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Domain.DTOs.SalesPage;

public class CategoryProductDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public List<ProductDto> Products { get; set; } = new();
}
