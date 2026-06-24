using POS.Domain.DTOs;
using POS.Domain.Models;

namespace POS.Repositories.Interfaces;

public interface ITablesRepository : IGenericRepository<Tables, TableDto>
{
    Task<Tables?> GetEntityByIdAsync(Guid id);
}
