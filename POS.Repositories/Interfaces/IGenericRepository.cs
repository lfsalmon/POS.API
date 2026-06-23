using POS.Domain.Results;

namespace POS.Repositories.Interfaces;

public interface IGenericRepository<TEntity, TDto>
    where TEntity : class
{
    Task<TDto> GetByIdAsync(Guid id);
    Task<PagedResult<TDto>> GetPagedAsync(PaginationParams pagination);
    Task<TDto> AddAsync(TDto dto);
    Task<TDto> UpdateAsync(TDto dto);
    Task<TDto> DeletAsync(TDto dto);
    Task<List<TDto>> GetAll();

}
