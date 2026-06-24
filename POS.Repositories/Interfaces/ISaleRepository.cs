using POS.Domain.DTOs;
using POS.Domain.Models;

namespace POS.Repositories.Interfaces;

public interface ISaleRepository : IGenericRepository<Sale, SaleDto>
{
    Task<SaleDto?> GetPendingByTableIdAsync(Guid tableId);
    Task<Sale?> GetByIdWithDetailsEntityAsync(Guid id);
    Task<SaleDto?> UpdateWithDetailsAsync(SaleDto dto);
}
