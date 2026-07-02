namespace POS.API.Realtime.Models;

public static class RealtimeEventTypes
{
    public const string SaleCreated = nameof(SaleCreated);
    public const string OrderSent = nameof(OrderSent);
    public const string TableStatusChanged = nameof(TableStatusChanged);
}
