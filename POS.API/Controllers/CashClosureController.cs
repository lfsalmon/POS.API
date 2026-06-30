using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Domain.Constants;
using POS.Domain.DTOs;
using POS.Domain.DTOs.CashClosure;
using POS.Domain.Results;
using POS.Services.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace POS.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CashClosureController : ControllerBase
{
    private readonly ICashClosureService _cashClosureService;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _auditService;

    public CashClosureController(ICashClosureService cashClosureService, ICurrentUserService currentUser, IAuditService auditService)
    {
        _cashClosureService = cashClosureService;
        _currentUser = currentUser;
        _auditService = auditService;
    }

    [HttpGet("dashboard")]
    [Authorize(Policy = PermissionConstants.CashClosure_View)]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = _currentUser.GetUserId();
        if (userId is null) return Unauthorized();
        var result = await _cashClosureService.GetDashboardAsync(userId.Value);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Policy = PermissionConstants.CashClosure_View)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _cashClosureService.GetPagedAsync(pagination);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PermissionConstants.CashClosure_View)]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _cashClosureService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionConstants.CashClosure_Create)]
    public async Task<IActionResult> Create(CreateCashClosureDto dto)
    {
        var userId = _currentUser.GetUserId();
        if (userId is null) return Unauthorized();
        var result = await _cashClosureService.CreateClosureAsync(dto, userId.Value);
        if (!result.IsSuccess) return BadRequest(result);
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        await _auditService.LogAsync("CashClosure", result.Data?.Id, "Create", null, System.Text.Json.JsonSerializer.Serialize(result.Data, options), userId);
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }
}
