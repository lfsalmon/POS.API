using Microsoft.Identity.Client;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Services.Implementations;

public class SaleService : GenericService<Sale, SaleDto>, IGenericService<Sale, SaleDto>
{
    public ITablesRepository TableRepository { get; set; }
    public SaleService(IGenericRepository<Sale, SaleDto> repo, ITablesRepository tableRepository) : base(repo)
    {
        TableRepository = tableRepository;
    }

    public override async Task<OperationResult<SaleDto>> CreateAsync(SaleDto dto)
    {
        try
        {
            if (dto.Status == SaleStatus.PENDING)
            {
                var currentTable = await TableRepository.GetByIdAsync(dto.TableID);
                if (currentTable is null)
                {
                    return OperationResult<SaleDto>.Failure($"Problema con la tabla, favor de confirmar que este correcta la tabla {dto.TableID}");
                }

                currentTable.TableStatus = Domain.Models.enums.TableStatus.Occupied;
                var serviceOperation = await TableRepository.UpdateAsync(currentTable);
                if (serviceOperation is null)
                {
                    return OperationResult<SaleDto>.Failure($"Problema con la tabla al intentar actualizar valida la tabla {currentTable.Name} {dto.TableID}");
                }
            }
            return await base.CreateAsync(dto);
        }
        catch (Exception ex)
        {
            return OperationResult<SaleDto>.Failure(ex.Message);
        }

    }
}
