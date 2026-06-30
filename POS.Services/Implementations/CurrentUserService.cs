using POS.Domain.Constants;
using POS.Services.Interfaces;
using System.Security.Claims;

namespace POS.Services.Implementations;

public static class ClaimsPrincipalExtensions
{
    public static string? FindFirstValue(this ClaimsPrincipal principal, string claimType)
    {
        return principal.FindFirst(claimType)?.Value;
    }
}

public class CurrentUserService : ICurrentUserService
{
    private readonly ClaimsPrincipal _user;

    public CurrentUserService(ClaimsPrincipal user)
    {
        _user = user;
    }

    public Guid? GetUserId()
    {
        var value = _user.FindFirstValue(CustomClaimTypes.UserId)
                    ?? _user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(value, out var id))
            return id;
        return null;
    }

    public string? GetUsername()
    {
        return _user.FindFirstValue(CustomClaimTypes.Username)
               ?? _user.FindFirstValue(ClaimTypes.UserData);
    }

    public IEnumerable<string> GetRoles()
    {
        return _user.FindAll(ClaimTypes.Role).Select(c => c.Value);
    }

    public IEnumerable<string> GetPermissions()
    {
        return _user.FindAll(CustomClaimTypes.Permission).Select(c => c.Value);
    }

    public bool HasPermission(string permission)
    {
        return _user.HasClaim(CustomClaimTypes.Permission, permission);
    }

    public bool HasAnyPermission(params string[] permissions)
    {
        return permissions.Any(HasPermission);
    }

    public bool HasAllPermissions(params string[] permissions)
    {
        return permissions.All(HasPermission);
    }
}
