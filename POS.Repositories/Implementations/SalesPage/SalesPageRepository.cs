using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.DTOs.SalesPage;
using POS.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Repositories.Interfaces.SalesPage;

public class SalesPageRepository: ISalesPageRepository
{
    protected readonly POSContext _db;

    public SalesPageRepository(POSContext db)
    {
        _db = db;
    }

    public async Task<List<Category>> GetCategoryProductsAsync()
    {
        return await _db.Categories
                    .Include(x => x.Products)
                    .ToListAsync();
    }


}
