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
[Authorize]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IGenericService<Role, RoleDto> _service;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUser;

    public RolesController(IGenericService<Role, RoleDto> service, IAuditService auditService, ICurrentUserService currentUser)
    {
        _service = service;
        _auditService = auditService;
        _currentUser = currentUser;
    }

    [HttpGet]
    [Authorize(Policy = PermissionConstants.Roles_View)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _service.GetPagedAsync(pagination);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PermissionConstants.Roles_View)]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionConstants.Roles_Create)]
    public async Task<IActionResult> Create(RoleDto dto)
    {
        var result = await _service.CreateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        await _auditService.LogAsync("Role", result.Data?.Id, "Create", null, System.Text.Json.JsonSerializer.Serialize(result.Data, options), _currentUser.GetUserId());
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = PermissionConstants.Roles_Edit)]
    public async Task<IActionResult> Update(Guid id, RoleDto dto)
    {
        if (id != dto.Id) return BadRequest(OperationResult<RoleDto>.Failure("Id mismatch"));
        var result = await _service.UpdateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        await _auditService.LogAsync("Role", id, "Update", null, System.Text.Json.JsonSerializer.Serialize(result.Data, options), _currentUser.GetUserId());
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = PermissionConstants.Roles_Delete)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var dto = new RoleDto { Id = id };
        var result = await _service.DeletAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        await _auditService.LogAsync("Role", id, "Delete", null, null, _currentUser.GetUserId());
        return Ok(result);
    }
}
