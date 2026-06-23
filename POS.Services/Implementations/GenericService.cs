using POS.Domain.Results;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;

namespace POS.Services.Implementations;

public class GenericService<TEntity, TDto> : IGenericService<TEntity, TDto>
    where TEntity : class
{
    protected readonly IGenericRepository<TEntity, TDto> _repo;

    public GenericService(IGenericRepository<TEntity, TDto> repo)
    {
        _repo = repo;
    }
    public virtual async Task<OperationResult<PagedResult<TDto>>> GetPagedAsync(PaginationParams pagination)
    {
        try
        {
            var result= await _repo.GetPagedAsync(pagination);
            if(result is null)
                return OperationResult<PagedResult<TDto>>.Failure("No data found");
            return OperationResult<PagedResult<TDto>>.Success(result);
        }
        catch(Exception ex)
        {
            return OperationResult<PagedResult<TDto>>.Failure(ex.Message);
        }
    }
    public virtual async Task<OperationResult<List<TDto>>> GetAll()
    {
        try
        {
            var result = await _repo.GetAll();
            if (result is null)
                return OperationResult<List<TDto>>.Failure("No data found");
            return OperationResult<List<TDto>>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<List<TDto>>.Failure(ex.Message);
        }
    }
    public virtual async Task<OperationResult<TDto>> GetByIdAsync(Guid id)
    {
        try 
        {
            var result = await _repo.GetByIdAsync(id);
            if(result is null)
                return OperationResult<TDto>.Failure("No data found");
            return OperationResult<TDto>.Success(result);
        }
        catch(Exception ex)
        {
            return OperationResult<TDto>.Failure(ex.Message);
        }
    }
    public virtual async Task<OperationResult<TDto>> CreateAsync(TDto dto) 
    {
        try
        {
            var result = await _repo.AddAsync(dto);

            if (result is null)
                return OperationResult<TDto>.Failure("No data found");
            return OperationResult<TDto>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<TDto>.Failure(ex.Message);
        }
    }
    public virtual async Task<OperationResult<TDto>> UpdateAsync(TDto dto)
    {
        try
        {
            var result = await _repo.UpdateAsync(dto);

            if (result is null)
                return OperationResult<TDto>.Failure("No data found");
            return OperationResult<TDto>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<TDto>.Failure(ex.Message);
        }
    }
    public virtual async Task<OperationResult<TDto>> DeletAsync(TDto dto)
    {
        try
        {
            var result = await _repo.DeletAsync(dto);

            if (result is null)
                return OperationResult<TDto>.Failure("No data found");
            return OperationResult<TDto>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<TDto>.Failure(ex.Message);
        }
    }
}
