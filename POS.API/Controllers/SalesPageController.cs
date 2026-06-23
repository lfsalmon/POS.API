using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Domain.DTOs;
using POS.Repositories.Interfaces.SalesPage;
using POS.Services.Implementations;
using POS.Services.Interfaces;

namespace POS.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SalesPageController : ControllerBase
{
    private readonly ISalesPageService Service;

    public SalesPageController(ISalesPageService service)
    {
        Service = service;
    }
    

    [HttpGet("CategoriesProducts")]
    public async Task<IActionResult> CategoriesProducts()
    {
        var result = await Service.GetCategoryProductsAsync();
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }

}
