using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;

namespace POS.Services.Implementations;

public class TablesService : GenericService<Tables, TableDto>, ITablesService
{
    public TablesService(ITablesRepository repo) : base(repo)
    {
    }

    public override async Task<OperationResult<List<TableDto>>> GetAll()
    {
        try
        {
            var result = await _repo.GetAll();
            if (result is null)
                return OperationResult<List<TableDto>>.Failure("No data found");
            return OperationResult<List<TableDto>>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<List<TableDto>>.Failure(ex.Message);
        }
    }
}
