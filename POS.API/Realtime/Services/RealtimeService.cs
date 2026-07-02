using Microsoft.AspNetCore.SignalR;
using POS.API.Realtime.Hubs;
using POS.API.Realtime.Models;

namespace POS.API.Realtime.Services;

public sealed class RealtimeService : IRealtimeService
{
    private const string ReceiveRealtimeEvent = nameof(ReceiveRealtimeEvent);
    private readonly IHubContext<PosHub> _hubContext;

    public RealtimeService(IHubContext<PosHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task PublishAsync(RealtimeEvent realtimeEvent)
    {
        return _hubContext.Clients.All.SendAsync(ReceiveRealtimeEvent, realtimeEvent);
    }
}
