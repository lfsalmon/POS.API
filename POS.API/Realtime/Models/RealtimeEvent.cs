namespace POS.API.Realtime.Models;

public sealed class RealtimeEvent
{
    public required string EventType { get; init; }
    public required string EntityId { get; init; }
    public object? Payload { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}
