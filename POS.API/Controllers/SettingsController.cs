using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Domain.Constants;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Services.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly ISettingsService _service;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUser;

    public SettingsController(ISettingsService service, IAuditService auditService, ICurrentUserService currentUser)
    {
        _service = service;
        _auditService = auditService;
        _currentUser = currentUser;
    }

    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<IActionResult> GetPublicSettings()
    {
        var result = await _service.GetPublicSettingsAsync();
        return Ok(result.Data ?? []);
    }

    [Authorize]
    [HttpGet("AllSettings")]
    public async Task<IActionResult> AllSettings()
    {
        var result = await _service.GetAllsettingsAsync();
        return Ok(result.Data ?? []);
    }

    [Authorize]
    [HttpGet]
    [Authorize(Policy = PermissionConstants.Settings_View)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _service.GetPagedAsync(pagination);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("{id}")]
    [Authorize(Policy = PermissionConstants.Settings_View)]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    [Authorize(Policy = PermissionConstants.Settings_Edit)]
    public async Task<IActionResult> Create(SettingDto dto)
    {
        var result = await _service.CreateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        await _auditService.LogAsync("Setting", result.Data?.Id, "Create", null, System.Text.Json.JsonSerializer.Serialize(result.Data,options), _currentUser.GetUserId());
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }

    [Authorize]
    [HttpPut("{id}")]
    [Authorize(Policy = PermissionConstants.Settings_Edit)]
    public async Task<IActionResult> Update(Guid id, SettingDto dto)
    {
        if (id != dto.Id) return BadRequest(OperationResult<SettingDto>.Failure("Id mismatch"));
        var result = await _service.UpdateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        await _auditService.LogAsync("Setting", id, "Update", null, System.Text.Json.JsonSerializer.Serialize(result.Data, options), _currentUser.GetUserId());
        return Ok(result);
    }

    [Authorize]
    [HttpDelete("{id}")]
    [Authorize(Policy = PermissionConstants.Settings_Edit)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var dto = new SettingDto { Id = id };
        var result = await _service.DeletAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        await _auditService.LogAsync("Setting", id, "Delete", null, null, _currentUser.GetUserId());
        return Ok(result);
    }
}
