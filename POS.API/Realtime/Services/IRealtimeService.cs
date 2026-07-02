using POS.API.Realtime.Models;

namespace POS.API.Realtime.Services;

public interface IRealtimeService
{
    Task PublishAsync(RealtimeEvent realtimeEvent);
}
