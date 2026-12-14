using System.Globalization;

/// <summary>
/// Stores shared information used by discount rules while processing shipments.
/// Keeps monthly counters and discount totals separate for each calendar month.
/// </summary>
public class DiscountContext
{
    /// <summary>
    /// Tracks the number of large LP shipments processed in each month.
    /// </summary>
    public Dictionary<string, int> LargeShipmentCounts { get; } = new();

    /// <summary>
    /// Tracks the total discounts granted in each month.
    /// </summary>
    public Dictionary<string, decimal> MonthlyDiscountTotals { get; } = new();

    /// <summary>
    /// Gets the year and month identifier for a shipment.
    /// </summary>
    public static string GetMonthKey(DateOnly date)
    {
        return date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
    }
}
