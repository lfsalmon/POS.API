using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Models;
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

        var incomingVersion = string.IsNullOrEmpty(dto.RowVersion)
            ? null
            : Convert.FromBase64String(dto.RowVersion);
        if (incomingVersion is not null && !sale.RowVersion.AsSpan().SequenceEqual(incomingVersion))
        {
            throw new DbUpdateConcurrencyException(
                "La venta fue modificada por otro usuario. Recargue los datos e intente de nuevo.");
        }

        // Sync: incoming detail IDs
        var incomingIds = dto.Details?.Where(d => d.Id != Guid.Empty).Select(d => d.Id).ToHashSet() ?? [];

        // Remove details not present in incoming list
        var toRemove = sale.Details.Where(d => !incomingIds.Contains(d.Id)).ToList();
        foreach (var detail in toRemove)
            sale.Details.Remove(detail);

        // Upsert: update existing, insert new with next Orden
        var nextOrden = sale.Details.Any() ? sale.Details.Max(d => d.Orden) + 1 : 1;
        foreach (var detailDto in dto.Details ?? [])
        {
            var existing = detailDto.Id != Guid.Empty
                ? sale.Details.FirstOrDefault(d => d.Id == detailDto.Id)
                : null;
            if (existing != null)
            {
                existing.Quantity = detailDto.Quantity;
                existing.UnitPrice = detailDto.UnitPrice;
                existing.Subtotal = detailDto.Subtotal;
            }
            else
            {
                var entity = _mapper.Map<SaleDetail>(detailDto);
                if (entity.Orden == 0)
                    entity.Orden = nextOrden;
                sale.Details.Add(entity);
            }
        }

        sale.Status = dto.Status;
        sale.PaymentMethod = dto.PaymentMethod;
        sale.Tax = dto.Tax;
        sale.Subtotal = sale.Details.Sum(d => d.Subtotal);
        sale.Total = sale.Details.Sum(d => d.Subtotal);
        await _db.SaveChangesAsync();

        return MapToDto(sale);
    }
}
