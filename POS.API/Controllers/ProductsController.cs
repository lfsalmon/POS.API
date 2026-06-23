using Microsoft.AspNetCore.Mvc;
using POS.Domain.DTOs;
using POS.Domain.Models;
using POS.Domain.Results;
using POS.Services.Interfaces;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController: ControllerBase
{
    private readonly IGenericService<Product,ProductDto> _service;
    public ProductsController(IGenericService<Product, ProductDto> service) => _service = service;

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
    public async Task<IActionResult> Create(ProductDto product)
    {
        var result = await _service.CreateAsync(product);
        if (!result.IsSuccess) return BadRequest(result);
        return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, ProductDto product)
    {
        if (id != product.Id) return BadRequest(OperationResult<ProductDto>.Failure("Id mismatch"));
        var result = await _service.UpdateAsync(product);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var dto = new ProductDto { Id = id };
        var result = await _service.DeletAsync(dto);
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }
}
