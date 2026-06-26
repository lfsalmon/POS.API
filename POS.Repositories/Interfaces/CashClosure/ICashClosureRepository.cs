using POS.Domain.DTOs.CashClosure;
using POS.Domain.Models;
using POS.Domain.Results;

namespace POS.Repositories.Interfaces;

public class PaymentMethodSummary
{
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int Count { get; set; }
}

public class SalesPeriodDto
{
    public int ClosedCount { get; set; }
    public decimal ClosedAmount { get; set; }
    public int PendingCount { get; set; }
    public decimal PendingAmount { get; set; }
    public List<PaymentMethodSummary> PaymentMethodBreakdown { get; set; } = [];
}

public interface ICashClosureRepository
{
    Task<CashClosureDto?> GetLastClosureAsync();
    Task<CashClosure> AddAsync(CashClosure entity);
    Task<PagedResult<CashClosureDto>> GetPagedAsync(PaginationParams pagination);
    Task<CashClosureDto?> GetByIdAsync(Guid id);
    Task<SalesPeriodDto> GetSalesSinceAsync(DateTime since);
}
