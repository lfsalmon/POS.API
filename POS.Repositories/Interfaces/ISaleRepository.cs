using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;

namespace POS.Repositories.Interfaces;

public interface ISaleRepository : IGenericRepository<Sale, SaleDto>
{
    Task<SaleDto?> GetPendingByTableIdAsync(Guid tableId);
    Task<Sale?> GetByIdWithDetailsEntityAsync(Guid id);
    Task<SaleDto?> UpdateWithDetailsAsync(SaleDto dto);
    Task<PagedResult<SaleDto>> GetPagedFilteredAsync(PaginationParams pagination, DateTime? startDate, DateTime? endDate, string? status);
}
