using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Models.enums;
using POS.Domain.Results;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;

namespace POS.Services.Implementations;

public class SaleService : GenericService<Sale, SaleDto>, ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly ITablesRepository _tableRepository;

    public SaleService(
        ISaleRepository saleRepository,
        ITablesRepository tableRepository) : base(saleRepository)
    {
        _saleRepository = saleRepository;
        _tableRepository = tableRepository;
    }

    public override async Task<OperationResult<SaleDto>> CreateAsync(SaleDto dto)
    {
        try
        {
            if (dto.Status == SaleStatus.PENDING)
            {
                if (dto.TableID is null)
                    return OperationResult<SaleDto>.Failure("Debe seleccionar una mesa para crear una venta pendiente.");

                var existingPending = await _saleRepository.GetPendingByTableIdAsync(dto.TableID.Value);
                if (existingPending is not null)
                {
                    return OperationResult<SaleDto>.Failure(
                        $"Ya existe una venta pendiente (#{existingPending.Folio}) para esta mesa. " +
                        "Debe finalizarla antes de crear una nueva.");
                }

                var tableEntity = await _tableRepository.GetEntityByIdAsync(dto.TableID.Value);
                if (tableEntity is null)
                {
                    return OperationResult<SaleDto>.Failure(
                        $"Problema con la tabla, favor de confirmar que este correcta la tabla {dto.TableID}");
                }

                tableEntity.TableStatus = TableStatus.Occupied;
            }
            return await base.CreateAsync(dto);
        }
        catch (Exception ex)
        {
            return OperationResult<SaleDto>.Failure(ex.Message);
        }
    }

    public override async Task<OperationResult<SaleDto>> UpdateAsync(SaleDto dto)
    {
        try
        {
            var existingSale = await _saleRepository.GetByIdAsync(dto.Id);
            if (existingSale is null)
                return OperationResult<SaleDto>.Failure("Venta no encontrada.");

            if (existingSale.Status == SaleStatus.PENDING &&
                (dto.Status == SaleStatus.PAID || dto.Status == SaleStatus.CLOSEDBYUSER))
            {
                var tableId = dto.TableID is null || dto.TableID == Guid.Empty ? existingSale.TableID : dto.TableID;
                if (tableId.HasValue)
                {
                    var tableEntity = await _tableRepository.GetEntityByIdAsync(tableId.Value);
                    if (tableEntity is not null)
                    {
                        tableEntity.TableStatus = TableStatus.Available;
                    }
                }
            }

            var result = await _saleRepository.UpdateWithDetailsAsync(dto);
            if (result is null)
                return OperationResult<SaleDto>.Failure("Error al actualizar la venta.");

            return OperationResult<SaleDto>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<SaleDto>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<SaleDto>> GetPendingByTableIdAsync(Guid tableId)
    {
        try
        {
            var sale = await _saleRepository.GetPendingByTableIdAsync(tableId);
            if (sale is null)
                return OperationResult<SaleDto>.Failure("No hay venta pendiente para esta mesa.");
            return OperationResult<SaleDto>.Success(sale);
        }
        catch (Exception ex)
        {
            return OperationResult<SaleDto>.Failure(ex.Message);
        }
    }
}
