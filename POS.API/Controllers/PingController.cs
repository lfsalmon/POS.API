using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS.Data.Context;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
    private readonly POSContext _context;
    private readonly IWebHostEnvironment _env;

    public PingController(POSContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var siteName = await _context.Settings
            .Where(s => s.Key == "SiteName")
            .Select(s => s.Value)
            .FirstOrDefaultAsync();

        var companyName = await _context.Settings
            .Where(s => s.Key == "CompanyName")
            .Select(s => s.Value)
            .FirstOrDefaultAsync();

        var localIp = HttpContext.Connection.LocalIpAddress?.ToString() ?? "unknown";

        return Ok(new
        {
            status = "healthy",
            serverName = siteName ?? "POS Server",
            companyName = companyName ?? "Restaurant",
            version = "1.0.0",
            environment = _env.EnvironmentName,
            ip = localIp,
            apiVersion = "v1",
            timestamp = DateTime.UtcNow
        });
    }
}
