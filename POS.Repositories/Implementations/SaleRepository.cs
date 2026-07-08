using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Models.enums;
using POS.Domain.Results;
using POS.Repositories.Interfaces;

namespace POS.Repositories.Implementations;

public class SaleRepository : GenericRepository<Sale, SaleDto>, ISaleRepository
{
    public SaleRepository(POSContext db, IMapper mapper) : base(db, mapper) { }

    public async Task<SaleDto?> GetPendingByTableIdAsync(Guid tableId)
    {
        var sale = await _db.Sales
            .Include(s => s.Details)
            .FirstOrDefaultAsync(s => s.TableId == tableId && s.Status == SaleStatus.PENDING);
        return sale is null ? null : MapToDto(sale);
    }

    public async Task<Sale?> GetByIdWithDetailsEntityAsync(Guid id)
    {
        return await _db.Sales
            .Include(s => s.Details)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public override async Task<SaleDto> GetByIdAsync(Guid id)
    {
        var entity = await _db.Sales.Include(x=>x.Details).FirstOrDefaultAsync(x=>x.Id == id);
        if (entity is null) return null;
        return MapToDto(entity);
    }

    public async Task<SaleDto?> UpdateWithDetailsAsync(SaleDto dto)
    {
        var sale = await _db.Sales
            .Include(s => s.Details)
            .FirstOrDefaultAsync(s => s.Id == dto.Id);
        if (sale is null) return null;

        if (sale.Status != SaleStatus.PENDING)
        {
            throw new InvalidOperationException(
                "La venta ya fue pagada o cerrada. No se puede modificar.");
        }

        var incomingVersion = string.IsNullOrEmpty(dto.RowVersion)
            ? null
            : Convert.FromBase64String(dto.RowVersion);
        if (incomingVersion is not null && !sale.RowVersion.AsSpan().SequenceEqual(incomingVersion))
        {
            throw new DbUpdateConcurrencyException(
                "La venta fue modificada por otro usuario. Recargue los datos e intente de nuevo.");
        }

        sale.Status = dto.Status;
        sale.PaymentMethod = dto.PaymentMethod;
        sale.Tax = dto.Tax;
        sale.Subtotal = dto.Details?.Sum(x => x.Subtotal) ?? 0;
        sale.Tax = dto.Tax;
        sale.Total = sale.Subtotal + sale.Tax;
        sale.Details = dto.Details.Select(x=>_mapper.Map<SaleDetail>(x)).ToList();
        await _db.SaveChangesAsync();

        return MapToDto(sale);
    }

    public async Task<PagedResult<SaleDto>> GetPagedFilteredAsync(PaginationParams pagination, DateTime? startDate, DateTime? endDate, string? status)
    {
        var query = _db.Sales.AsQueryable();

        if (startDate.HasValue)
            query = query.Where(s => s.CreatedDate >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(s => s.CreatedDate <= endDate.Value);
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<SaleStatus>(status, ignoreCase: true, out var saleStatus))
            query = query.Where(s => s.Status == saleStatus);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(s => s.CreatedDate)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();
        var dtos = items.Select(MapToDto).ToList();
        return new PagedResult<SaleDto>(dtos, pagination.PageNumber, pagination.PageSize, total);
    }
}
