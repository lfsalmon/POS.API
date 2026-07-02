using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Repositories.Interfaces;

namespace POS.Repositories.Implementations;

public class TablesRepository : GenericRepository<Tables, TableDto>, ITablesRepository
{
    public TablesRepository(POSContext db, IMapper mapper) : base(db, mapper)
    {
    }

    public override async Task<List<TableDto>> GetAll()
    {
        var entities = await _db.Tables
            .Include(t => t.Sales)
                .ThenInclude(s => s.Details)
            .ToListAsync();

        return entities.Select(MapToDto).ToList();
    }

    public async Task<Tables?> GetEntityByIdAsync(Guid id)
    {
        return await _db.Tables.FindAsync(id);
    }
}
