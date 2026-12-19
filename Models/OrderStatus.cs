namespace RohithsFoodHub.Models;

public static class OrderStatus
{
    public const string Pending = "Pending";
    public const string Preparing = "Preparing";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = { Pending, Preparing, Delivered, Cancelled };

    public static string Css(string status) => "status status-" + (status ?? "").ToLowerInvariant();
}
