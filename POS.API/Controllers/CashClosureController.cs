using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Domain.DTOs.CashClosure;
using POS.Domain.Results;
using POS.Services.Interfaces;
using System.Security.Claims;

namespace POS.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CashClosureController : ControllerBase
{
    private readonly ICashClosureService _cashClosureService;

    public CashClosureController(ICashClosureService cashClosureService)
    {
        _cashClosureService = cashClosureService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await _cashClosureService.GetDashboardAsync(userId.Value);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _cashClosureService.GetPagedAsync(pagination);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _cashClosureService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCashClosureDto dto)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        var result = await _cashClosureService.CreateClosureAsync(dto, userId.Value);
        if (!result.IsSuccess) return BadRequest(result);
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }

    private Guid? GetUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(value)) return null;
        return Guid.TryParse(value, out var id) ? id : null;
    }
}
