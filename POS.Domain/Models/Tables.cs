using POS.Domain.Models.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace POS.Domain.Models;

public class Tables
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public decimal X { get; set; }
    public decimal Y { get; set; }
    public TableType TableType { get; set; }
    public TableStatus TableStatus { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    public virtual IEnumerable<Sale> Sales { get; set; }
}
