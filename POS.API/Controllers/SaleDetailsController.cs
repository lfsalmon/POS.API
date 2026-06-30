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
public class SaleDetailsController : ControllerBase
{
    private readonly IGenericService<SaleDetail, SaleDetailDto> _service;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _auditService;

    public SaleDetailsController(IGenericService<SaleDetail, SaleDetailDto> service, ICurrentUserService currentUser, IAuditService auditService)
    {
        _service = service;
        _currentUser = currentUser;
        _auditService = auditService;
    }

    [HttpGet]
    [Authorize(Policy = PermissionConstants.Sales_View)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _service.GetPagedAsync(pagination);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PermissionConstants.Sales_View)]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = PermissionConstants.Sales_Create)]
    public async Task<IActionResult> Create(SaleDetailDto dto)
    {
        var result = await _service.CreateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = PermissionConstants.Sales_Edit)]
    public async Task<IActionResult> Update(Guid id, SaleDetailDto dto)
    {
        if (id != dto.Id) return BadRequest(OperationResult<SaleDetailDto>.Failure("Id mismatch"));
        var result = await _service.UpdateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = PermissionConstants.Sales_Cancel)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var dto = new SaleDetailDto { Id = id };
        var result = await _service.DeletAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }
}
