using Microsoft.Extensions.Logging;
using POS.Data.Context;
using POS.Domain.Models;
using POS.Services.Interfaces;

namespace POS.Services.Implementations;

public class AuditService : IAuditService
{
    private readonly POSContext _context;
    private readonly ILogger<AuditService> _logger;

    public AuditService(POSContext context, ILogger<AuditService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task LogAsync(string entityName, Guid? entityId, string action, string? oldValues, string? newValues, Guid? userId)
    {
        try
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
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to save audit log for {EntityName} {Action}", entityName, action);
        }
    }
}
