using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using POS.Domain.DTOs;
using POS.Domain.Results;
using POS.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly IUserService _userService;

    public AuthController(IConfiguration config, IUserService userService)
    {
        _config = config;
        _userService = userService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult>Login([FromBody] LoginDto dto)
    {
        if (dto == null) return BadRequest();
        var acount = await _userService.Login(dto);
        if (!acount.IsSuccess)
        {
            return Unauthorized(new { message = "Invalid credentials" });
        }

        var token = GenerateToken(acount.Data);
        return Ok(new { token });
    }

 

    private string GenerateToken(AccountDto acount)
    {
        var jwtSection = _config.GetSection("Jwt");
        var key = jwtSection.GetValue<string>("Key");
        var issuer = jwtSection.GetValue<string>("Issuer");
        var audience = jwtSection.GetValue<string>("Audience");
        var expiryMinutes = jwtSection.GetValue<int>("ExpiryMinutes");

        var claims = new[] 
        {
            new Claim(ClaimTypes.NameIdentifier, acount.UserId.ToString()),
            new Claim(ClaimTypes.UserData, acount.Username),
            new Claim(ClaimTypes.Name, acount.FirstName),
            new Claim(ClaimTypes.Surname, acount.LastName ?? string.Empty),
        };

        foreach (var role in acount.Roles)
        {
            claims = claims.Append(new Claim(ClaimTypes.Role, role.Name)).ToArray();
            foreach (var permission in role.Permissions)
            {
                claims = claims.Append(new Claim(ClaimTypes.UserData, permission.Name)).ToArray();
            }
        }
        var keyBytes = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds = new SigningCredentials(keyBytes, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

  
}
