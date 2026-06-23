using POS.Domain.DTOs.SalesPage;
using POS.Domain.Models;
using POS.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Repositories.Interfaces.SalesPage;

public interface ISalesPageService
{
    Task<OperationResult<List<CategoryProductDto>>> GetCategoryProductsAsync();


}
