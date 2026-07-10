using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;

namespace POS.Services.Interfaces;

public interface ISaleService : IGenericService<Sale, SaleDto>
{
    Task<OperationResult<SaleDto>> GetPendingByTableIdAsync(Guid tableId);
    Task<OperationResult<SaleDto>> GetOrCreateDailyComandaAsync();
    Task<OperationResult<PagedResult<SaleDto>>> GetFilteredPagedAsync(PaginationParams pagination, DateTime? startDate, DateTime? endDate, string? status);
}
