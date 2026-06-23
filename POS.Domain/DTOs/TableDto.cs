using POS.Domain.Models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Domain.DTOs;

public class TableDto : GenericDto
{
    public string Name { get; set; }
    public string Code { get; set; }
    public decimal X { get; set; }
    public decimal Y { get; set; }
    public TableType TableType { get; set; }
    public TableStatus TableStatus { get; set; }
    public List<SaleDto>? Sales { get; set; }
}
