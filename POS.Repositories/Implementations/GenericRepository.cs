using AutoMapper;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.Results;
using POS.Repositories.Interfaces;

namespace POS.Repositories.Implementations;

public class GenericRepository<TEntity, TDto> : IGenericRepository<TEntity, TDto>
    where TDto : GenericDto
    where TEntity : class
{
    protected readonly POSContext _db;
    protected readonly IMapper _mapper;

    public GenericRepository(POSContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    protected virtual TDto MapToDto(TEntity entity) => _mapper.Map<TDto>(entity);
    protected virtual TEntity MapToEntity(TDto dto) => _mapper.Map<TEntity>(dto);

    public virtual async Task<TDto> GetByIdAsync(Guid id)
    {
        var entity = await _db.Set<TEntity>().FindAsync(id);
        if (entity is null) return null;
        return MapToDto(entity);
    }

    public virtual async Task<PagedResult<TDto>> GetPagedAsync(PaginationParams pagination)
    {
        var query = _db.Set<TEntity>().AsQueryable();
        var total = await query.CountAsync();
        var items = await query
            .OrderBy(e => EF.Property<Guid>(e, "Id"))
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();
        var dtos = items.Select(MapToDto).ToList();
        var paged = new PagedResult<TDto>(dtos, pagination.PageNumber, pagination.PageSize, total);
        return paged;
    }

    public virtual async Task<TDto> AddAsync(TDto dto)
    {
        var entity = MapToEntity(dto);
        _db.Set<TEntity>().Add(entity);
        await _db.SaveChangesAsync();
        return MapToDto(entity);
    }

    public virtual async Task<TDto> UpdateAsync(TDto dto)
    {
        var entity = await _db.Set<TEntity>().FindAsync(dto.Id);
        if (entity is null) return null;
        _mapper.Map(dto, entity);
        await _db.SaveChangesAsync();

        return MapToDto(entity);
    }

    public virtual async Task<TDto> DeletAsync(TDto dto)
    {
        var entity = await _db.Set<TEntity>().FindAsync(dto.Id);
        if (entity is null) return null;
        _db.Set<TEntity>().Remove(entity);
        await _db.SaveChangesAsync();
        return dto;
    }

    public virtual async Task<List<TDto>> GetAll()
    {
        var entities = await _db.Set<TEntity>().ToListAsync();
        return entities.Select(MapToDto).ToList();
    }
        
   
}
