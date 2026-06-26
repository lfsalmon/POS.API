using POS.Domain.DTOs.CashClosure;
using POS.Domain.Results;

namespace POS.Services.Interfaces;

public interface ICashClosureService
{
    Task<OperationResult<CashClosureDashboardDto>> GetDashboardAsync(Guid userId);
    Task<OperationResult<CashClosureDto>> CreateClosureAsync(CreateCashClosureDto dto, Guid userId);
    Task<OperationResult<PagedResult<CashClosureDto>>> GetPagedAsync(PaginationParams pagination);
    Task<OperationResult<CashClosureDto>> GetByIdAsync(Guid id);
}
