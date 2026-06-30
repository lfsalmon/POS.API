using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Domain.Constants;
using POS.Repositories.Interfaces.SalesPage;

namespace POS.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SalesPageController : ControllerBase
{
    private readonly ISalesPageService _service;

    public SalesPageController(ISalesPageService service)
    {
        _service = service;
    }

    [HttpGet("CategoriesProducts")]
    [Authorize(Policy = PermissionConstants.Sales_View)]
    public async Task<IActionResult> CategoriesProducts()
    {
        var result = await _service.GetCategoryProductsAsync();
        if (!result.IsSuccess) return BadRequest(result);
        return Ok(result);
    }
}
