using POS.Domain.DTOs.CashClosure;
using POS.Domain.Models;
using POS.Domain.Results;

namespace POS.Repositories.Interfaces;

public class SalesPeriodDto
{
    public int TotalSales { get; set; }
    public decimal TotalAmount { get; set; }
}

public interface ICashClosureRepository
{
    Task<CashClosureDto?> GetLastClosureAsync();
    Task<CashClosure> AddAsync(CashClosure entity);
    Task<PagedResult<CashClosureDto>> GetPagedAsync(PaginationParams pagination);
    Task<CashClosureDto?> GetByIdAsync(Guid id);
    Task<SalesPeriodDto> GetSalesSinceAsync(DateTime since);
}
