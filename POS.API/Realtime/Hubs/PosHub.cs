using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace POS.API.Realtime.Hubs;

[Authorize]
public sealed class PosHub : Hub
{
}
