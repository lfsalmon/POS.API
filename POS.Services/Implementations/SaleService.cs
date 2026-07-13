using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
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
    private readonly POSContext _db;

    public SaleService(
        ISaleRepository saleRepository,
        ITablesRepository tableRepository,
        POSContext db) : base(saleRepository)
    {
        _saleRepository = saleRepository;
        _tableRepository = tableRepository;
        _db = db;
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

                //if (tableEntity.TableType == TableType.Delivery && dto.Details is not null)
                //{

                //}
                var nextOrden = dto.Details.Any() ? dto.Details.Max(d => d.Orden) + 1 : 1;
                foreach (var detail in dto.Details.Where(d => d.Orden == 0))
                    detail.Orden = nextOrden;

                await using var transaction = await _db.Database.BeginTransactionAsync();

                tableEntity.TableStatus = TableStatus.Occupied;
                var result = await base.CreateAsync(dto);
                if (!result.IsSuccess)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                await transaction.CommitAsync();
                return result;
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
                        await using var transaction = await _db.Database.BeginTransactionAsync();

                        tableEntity.TableStatus = TableStatus.Available;
                        var updateResult = await _saleRepository.UpdateWithDetailsAsync(dto);
                        if (updateResult is null)
                        {
                            await transaction.RollbackAsync();
                            return OperationResult<SaleDto>.Failure("Error al actualizar la venta.");
                        }

                        await transaction.CommitAsync();
                        return OperationResult<SaleDto>.Success(updateResult);
                    }
                }
            }

            var result = await _saleRepository.UpdateWithDetailsAsync(dto);
            if (result is null)
                return OperationResult<SaleDto>.Failure("Error al actualizar la venta.");

            return OperationResult<SaleDto>.Success(result);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return OperationResult<SaleDto>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<PagedResult<SaleDto>>> GetFilteredPagedAsync(PaginationParams pagination, DateTime? startDate, DateTime? endDate, string? status)
    {
        try
        {
            var result = await _saleRepository.GetPagedFilteredAsync(pagination, startDate, endDate, status);
            return OperationResult<PagedResult<SaleDto>>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<PagedResult<SaleDto>>.Failure(ex.Message);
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

    public async Task<OperationResult<SaleDto>> GetOrCreateDailyComandaAsync()
    {
        try
        {
            var deliveryTable = await _db.Tables
                .FirstOrDefaultAsync(t => t.TableType == TableType.Delivery);
            if (deliveryTable is null)
                return OperationResult<SaleDto>.Failure("No se encontró la mesa de Delivery configurada.");

            var existing = await _saleRepository.GetPendingByTableIdAsync(deliveryTable.Id);
            if (existing is not null)
                return OperationResult<SaleDto>.Success(existing);

            var newSaleDto = new SaleDto
            {
                Status = SaleStatus.PENDING,
                TableID = deliveryTable.Id,
                Subtotal = 0,
                Tax = 0,
                Total = 0,
                Details = []
            };

            return await CreateAsync(newSaleDto);
        }
        catch (Exception ex)
        {
            return OperationResult<SaleDto>.Failure(ex.Message);
        }
    }
}
