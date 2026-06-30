using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using POS.Domain.Constants;
using POS.Domain.DTOs;
using POS.Domain.Results;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace POS.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;
    private readonly IUserService _userService;
    private readonly IAuditService _auditService;

    public AuthService(IConfiguration config, IUserService userService, IAuditService auditService)
    {
        _config = config;
        _userService = userService;
        _auditService = auditService;
    }

    public async Task<OperationResult<string>> LoginAsync(LoginDto loginRequest)
    {
        var accountResult = await _userService.Login(loginRequest);
        if (!accountResult.IsSuccess || accountResult.Data is null)
        {
            return OperationResult<string>.Failure("Invalid credentials");
        }

        var token = GenerateToken(accountResult.Data);

        await _auditService.LogAsync("Auth", null, "Login", null, null, accountResult.Data.UserId);

        return OperationResult<string>.Success(token);
    }

    private string GenerateToken(AccountDto account)
    {
        var jwtSection = _config.GetSection("Jwt");
        var key = jwtSection["Key"];
        var issuer = jwtSection["Issuer"];
        var audience = jwtSection["Audience"];
        var expiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var exp) ? exp : 500;

        var claims = new List<Claim>
        {
            new(CustomClaimTypes.UserId, account.UserId.ToString()),
            new(CustomClaimTypes.Username, account.Username ?? string.Empty),
            new(ClaimTypes.NameIdentifier, account.UserId.ToString()),
            new(ClaimTypes.Name, account.FirstName ?? string.Empty),
            new(ClaimTypes.Surname, account.LastName ?? string.Empty),
        };

        foreach (var role in account.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role.Name ?? string.Empty));
            if (role.Permissions is not null)
            {
                foreach (var permission in role.Permissions)
                {
                    claims.Add(new Claim(CustomClaimTypes.Permission, permission.Code ?? string.Empty));
                }
            }
        }

        var keyBytes = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));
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
