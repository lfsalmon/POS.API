using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS.API.Realtime.Models;
using POS.API.Realtime.Services;
using POS.Domain.Constants;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Models.enums;
using POS.Domain.Results;
using POS.Services.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace POS.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ISaleService _saleService;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUser;
    private readonly IRealtimeService _realtimeService;

    public SalesController(ISaleService saleService, IAuditService auditService, ICurrentUserService currentUser, IRealtimeService realtimeService)
    {
        _saleService = saleService;
        _auditService = auditService;
        _currentUser = currentUser;
        _realtimeService = realtimeService;
    }

    [HttpGet]
    [Authorize(Policy = PermissionConstants.Sales_View)]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] string? status)
    {
        OperationResult<PagedResult<SaleDto>> result;

        if (startDate.HasValue || endDate.HasValue || !string.IsNullOrEmpty(status))
            result = await _saleService.GetFilteredPagedAsync(pagination, startDate, endDate, status);
        else
            result = await _saleService.GetPagedAsync(pagination);

        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PermissionConstants.Sales_View)]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _saleService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [HttpGet("byTable/{tableId}")]
    [Authorize(Policy = PermissionConstants.Sales_View)]
    public async Task<IActionResult> GetByTable(Guid tableId)
    {
        var result = await _saleService.GetPendingByTableIdAsync(tableId);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [HttpGet("delivery-comanda")]
    [Authorize(Policy = PermissionConstants.Sales_View)]
    public async Task<IActionResult> GetDeliveryComanda()
    {
        var result = await _saleService.GetOrCreateDailyComandaAsync();
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionConstants.Sales_Create)]
    public async Task<IActionResult> Create(SaleDto dto)
    {
        var userId = _currentUser.GetUserId();
        if (userId is null) return Unauthorized();
        dto.UserId = userId.Value;
        var result = await _saleService.CreateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        await _auditService.LogAsync("Sale", result.Data?.Id, "Create", null, System.Text.Json.JsonSerializer.Serialize(result.Data, options), _currentUser.GetUserId());
        await PublishSaleCreatedAsync(result.Data!);
        await PublishSaleStatusRealtimeEventsAsync(result.Data!);
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = PermissionConstants.Sales_Edit)]
    public async Task<IActionResult> Update(Guid id, SaleDto dto)
    {
        if (id != dto.Id) return BadRequest(OperationResult<SaleDto>.Failure("Id mismatch"));
        try
        {
            var result = await _saleService.UpdateAsync(dto);
            if (!result.IsSuccess) return BadRequest(result);
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };
            await _auditService.LogAsync("Sale", id, "Update", null, System.Text.Json.JsonSerializer.Serialize(result.Data, options), _currentUser.GetUserId());
            await PublishSaleStatusRealtimeEventsAsync(result.Data!);
            return Ok(result);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            return Conflict(OperationResult<SaleDto>.Failure(ex.Message));
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = PermissionConstants.Sales_Cancel)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var dto = new SaleDto { Id = id };
        var result = await _saleService.DeletAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        await _auditService.LogAsync("Sale", id, "Cancel", null, null, _currentUser.GetUserId());
        return Ok(result);
    }

    private Task PublishSaleCreatedAsync(SaleDto sale)
    {
        return _realtimeService.PublishAsync(new RealtimeEvent
        {
            EventType = RealtimeEventTypes.SaleCreated,
            EntityId = sale.Id.ToString(),
            Payload = sale
        });
    }

    private async Task PublishSaleStatusRealtimeEventsAsync(SaleDto sale)
    {
        if (sale.Status == SaleStatus.PENDING)
        {
            await _realtimeService.PublishAsync(new RealtimeEvent
            {
                EventType = RealtimeEventTypes.OrderSent,
                EntityId = sale.Id.ToString(),
                Payload = sale
            });

            if (sale.TableID.HasValue)
            {
                await PublishTableStatusChangedAsync(sale.TableID.Value, TableStatus.Occupied, sale);
            }
        }

        if ((sale.Status == SaleStatus.PAID || sale.Status == SaleStatus.CLOSEDBYUSER) && sale.TableID.HasValue)
        {
            await PublishTableStatusChangedAsync(sale.TableID.Value, TableStatus.Available, sale);
        }
    }

    private Task PublishTableStatusChangedAsync(Guid tableId, TableStatus status, SaleDto sale)
    {
        return _realtimeService.PublishAsync(new RealtimeEvent
        {
            EventType = RealtimeEventTypes.TableStatusChanged,
            EntityId = tableId.ToString(),
            Payload = new
            {
                TableId = tableId,
                TableStatus = status,
                Sale = sale
            }
        });
    }
}
