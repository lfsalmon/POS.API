using POS.Domain.DTOs;
using POS.Domain.Results;

namespace POS.Services.Interfaces;

public interface IGenericService<TEntity, TDto>
{
    Task<OperationResult<PagedResult<TDto>>> GetPagedAsync(PaginationParams pagination);
    Task<OperationResult<TDto>> GetByIdAsync(Guid id);
    Task<OperationResult<TDto>> CreateAsync(TDto dto);
    Task<OperationResult<TDto>> UpdateAsync(TDto dto);
    Task<OperationResult<TDto>> DeletAsync(TDto dto);
    Task<OperationResult<List<TDto>>> GetAll();
}
