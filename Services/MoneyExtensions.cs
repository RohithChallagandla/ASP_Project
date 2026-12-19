using System.Globalization;

namespace RohithsFoodHub.Services;

public static class MoneyExtensions
{
    // 1234.5 -> ₹1,234.50 (same format on every PC, whatever the Windows region is)
    public static string Money(this decimal value) =>
        "₹" + value.ToString("N2", CultureInfo.InvariantCulture);
}
