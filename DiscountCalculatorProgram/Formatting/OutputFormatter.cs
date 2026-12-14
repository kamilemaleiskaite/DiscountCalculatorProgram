using System.Globalization;

/// <summary>
/// Formats shipment results for console output.
/// </summary>
public class OutputFormatter
{
    /// <summary>
    /// Converts a shipment result into a formatted output line.
    /// </summary>
    public string Format(ShipmentResult result)
    {
        return string.Join(" ",
            result.Shipment.Date.ToString("yyyy-MM-dd"),
            result.Shipment.PackageSize,
            result.Shipment.Provider,
            result.OriginalPrice.ToString("0.00", CultureInfo.InvariantCulture),
            result.Discount.ToString("0.00", CultureInfo.InvariantCulture),
            result.FinalPrice.ToString("0.00", CultureInfo.InvariantCulture));
    }
}