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

        var isDelibverytable=await _db.Tables.FirstOrDefaultAsync(x => x.Id == dto.TableID);

        if (isDelibverytable?.TableType == Domain.Models.enums.TableType.Delivery)
        {
            var lastSale = (sale?.Details?.Max(x => x.Orden) ?? 0) ;
            foreach (var detail in dto.Details)
            {
                if (detail.Orden == 0)
                {
                    detail.Orden = lastSale+1;
                }
                sale.Details.Add(_mapper.Map<SaleDetail>(detail));
            }
        }
        else
        {
            sale.Details = dto.Details.Select(x => _mapper.Map<SaleDetail>(x)).ToList();
        }
        sale.Status = dto.Status;
        sale.PaymentMethod = dto.PaymentMethod;
        sale.Tax = dto.Tax;
        sale.Subtotal = dto.Details?.Sum(x => x.Subtotal) ?? 0;
        sale.Total = dto.Details?.Sum(x => x.Subtotal) ?? 0;
        //sale.Details = dto.Details.Select(x=>_mapper.Map<SaleDetail>(x)).ToList();
        await _db.SaveChangesAsync();

        return MapToDto(sale);
    }
}
