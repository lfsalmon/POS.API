using Microsoft.AspNetCore.Mvc;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Services.Interfaces;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SaleDetailsController : ControllerBase
{
    private readonly IGenericService<SaleDetail, SaleDetailDto> _service;
    public SaleDetailsController(IGenericService<SaleDetail, SaleDetailDto> service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _service.GetPagedAsync(pagination);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound(result);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SaleDetailDto dto)
    {
        var result = await _service.CreateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, SaleDetailDto dto)
    {
        if (id != dto.Id) return BadRequest(OperationResult<SaleDetailDto>.Failure("Id mismatch"));
        var result = await _service.UpdateAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var dto = new SaleDetailDto { Id = id };
        var result = await _service.DeletAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }
}
