using POS.Domain.DTOs;
using POS.Domain.Results;

namespace POS.Services.Interfaces;

public interface ICurrentUserService
{
    Guid? GetUserId();
    string? GetUsername();
    IEnumerable<string> GetRoles();
    IEnumerable<string> GetPermissions();
    bool HasPermission(string permission);
    bool HasAnyPermission(params string[] permissions);
    bool HasAllPermissions(params string[] permissions);
}
