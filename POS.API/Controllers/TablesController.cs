using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.API.Realtime.Models;
using POS.API.Realtime.Services;
using POS.Domain.Constants;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Services.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace POS.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TablesController : ControllerBase
{
    private readonly ITablesService _service;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUser;
    private readonly IRealtimeService _realtimeService;

    public TablesController(ITablesService service, IAuditService auditService, ICurrentUserService currentUser, IRealtimeService realtimeService)
    {
        _service = service;
        _auditService = auditService;
        _currentUser = currentUser;
        _realtimeService = realtimeService;
    }

    [HttpGet]
    [Authorize(Policy = PermissionConstants.Tables_View)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _service.GetPagedAsync(pagination);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("all")]
    [Authorize(Policy = PermissionConstants.Tables_View)]
    public async Task<IActionResult> GetAllTables()
    {
        var result = await _service.GetAll();
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PermissionConstants.Tables_View)]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionConstants.Tables_Edit)]
    public async Task<IActionResult> Create(TableDto dto)
    {
        var result = await _service.CreateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        await _auditService.LogAsync("Table", result.Data?.Id, "Create", null, System.Text.Json.JsonSerializer.Serialize(result.Data, options), _currentUser.GetUserId());
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = PermissionConstants.Tables_Edit)]
    public async Task<IActionResult> Update(Guid id, TableDto dto)
    {
        if (id != dto.Id) return BadRequest(OperationResult<TableDto>.Failure("Id mismatch"));
        var result = await _service.UpdateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        await _auditService.LogAsync("Table", id, "Update", null, System.Text.Json.JsonSerializer.Serialize(result.Data, options), _currentUser.GetUserId());
        await _realtimeService.PublishAsync(new RealtimeEvent
        {
            EventType = RealtimeEventTypes.TableStatusChanged,
            EntityId = result.Data!.Id.ToString(),
            Payload = result.Data
        });
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = PermissionConstants.Tables_Edit)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var dto = new TableDto { Id = id };
        var result = await _service.DeletAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        await _auditService.LogAsync("Table", id, "Delete", null, null, _currentUser.GetUserId());
        return Ok(result);
    }
}
