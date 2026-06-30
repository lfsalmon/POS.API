using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Domain.Constants;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Services.Interfaces;

namespace POS.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IGenericService<AuditLog, AuditLogDto> _service;
    public AuditLogsController(IGenericService<AuditLog, AuditLogDto> service) => _service = service;

    [HttpGet]
    [Authorize(Policy = PermissionConstants.Audit_View)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _service.GetPagedAsync(pagination);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PermissionConstants.Audit_View)]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }
}
