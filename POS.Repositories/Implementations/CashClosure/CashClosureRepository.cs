using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs.CashClosure;
using POS.Domain.Models;
using POS.Domain.Models.enums;
using POS.Domain.Results;
using POS.Repositories.Interfaces;

namespace POS.Repositories.Implementations;

public class CashClosureRepository : ICashClosureRepository
{
    protected readonly POSContext _db;
    protected readonly IMapper _mapper;

    public CashClosureRepository(POSContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<CashClosureDto?> GetLastClosureAsync()
    {
        var entity = await _db.CashClosures
            .OrderByDescending(c => c.CreatedDate)
            .Include(c => c.User)
            .FirstOrDefaultAsync();

        return entity is null ? null : MapToDto(entity);
    }

    public async Task<CashClosure> AddAsync(CashClosure entity)
    {
        _db.CashClosures.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<PagedResult<CashClosureDto>> GetPagedAsync(PaginationParams pagination)
    {
        var query = _db.CashClosures
            .Include(c => c.User)
            .OrderByDescending(c => c.CreatedDate);

        var total = await query.CountAsync();
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        var dtos = items.Select(MapToDto).ToList();
        return new PagedResult<CashClosureDto>(dtos, pagination.PageNumber, pagination.PageSize, total);
    }

    public async Task<CashClosureDto?> GetByIdAsync(Guid id)
    {
        var entity = await _db.CashClosures
            .Include(c => c.User)
            .Include(c => c.PaymentSummaries)
            .FirstOrDefaultAsync(c => c.Id == id);

        return entity is null ? null : MapToDto(entity);
    }

    public async Task<SalesPeriodDto> GetSalesSinceAsync(DateTime since)
    {
        var closed = await _db.Sales
            .Where(s => (s.Status == SaleStatus.PAID || s.Status == SaleStatus.CLOSEDBYUSER) && s.CreatedDate > since)
            .ToListAsync();

        var pending = await _db.Sales
            .Where(s => s.Status == SaleStatus.PENDING && s.CreatedDate > since)
            .ToListAsync();

        var breakdown = closed
            .GroupBy(s => string.IsNullOrWhiteSpace(s.PaymentMethod) ? "Sin especificar" : s.PaymentMethod)
            .Select(g => new PaymentMethodSummary
            {
                PaymentMethod = g.Key,
                TotalAmount = g.Sum(s => s.Total),
                Count = g.Count()
            })
            .ToList();

        return new SalesPeriodDto
        {
            ClosedCount = closed.Count,
            ClosedAmount = closed.Sum(s => s.Total),
            PendingCount = pending.Count,
            PendingAmount = pending.Sum(s => s.Total),
            PaymentMethodBreakdown = breakdown
        };
    }

    private CashClosureDto MapToDto(CashClosure entity)
    {
        var dto = _mapper.Map<CashClosureDto>(entity);
        dto.UserName = entity.User is not null
            ? $"{entity.User.FirstName} {entity.User.LastName}".Trim()
            : null;
        return dto;
    }
}
