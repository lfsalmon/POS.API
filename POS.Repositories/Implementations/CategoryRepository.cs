using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Repositories.Interfaces;

namespace POS.Repositories.Implementations;

public class CategoryRepository : GenericRepository<Category, CategoryDto>, IGenericRepository<Category, CategoryDto>
{
    public CategoryRepository(POSContext db, IMapper mapper) : base(db, mapper)
    {
    }

    public override async Task<PagedResult<CategoryDto>> GetPagedAsync(PaginationParams pagination)
    {
        var query = _db.Categories
            .Include(c => c.Products)
            .AsQueryable();

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(c => EF.Property<Guid>(c, "Id"))
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        var dtos = items.Select(MapToDto).ToList();
        return new PagedResult<CategoryDto>(dtos, pagination.PageNumber, pagination.PageSize, total);
    }
}
