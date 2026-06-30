using POS.Domain.Models;
using POS.Domain.Results;

namespace POS.Services.Interfaces;

public interface IAuditService
{
    Task LogAsync(string entityName, Guid? entityId, string action, string? oldValues, string? newValues, Guid? userId);
}
