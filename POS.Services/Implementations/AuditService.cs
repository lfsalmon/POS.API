using POS.Data.Context;
using POS.Domain.Models;
using POS.Services.Interfaces;

namespace POS.Services.Implementations;

public class AuditService : IAuditService
{
    private readonly POSContext _context;

    public AuditService(POSContext context)
    {
        _context = context;
    }

    public async Task LogAsync(string entityName, Guid? entityId, string action, string? oldValues, string? newValues, Guid? userId)
    {
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            OldValues = oldValues,
            NewValues = newValues,
            UserId = userId,
            CreatedDate = DateTime.UtcNow
        };
        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}
