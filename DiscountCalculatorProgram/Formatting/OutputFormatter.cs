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
        string discount = result.Discount == 0m
            ? "-"
            : result.Discount.ToString("0.00", CultureInfo.InvariantCulture);

        return string.Join(" ",
            result.Shipment.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            result.Shipment.PackageSize,
            result.Shipment.Provider,
            result.FinalPrice.ToString("0.00", CultureInfo.InvariantCulture),
            discount);
    }
}