using System.Globalization;
using DiscountCalculatorProgram.Enums;

/// <summary>
/// Parses and validates shipment transactions from input lines.
/// </summary>
public class ShipmentParser
{
    /// <summary>
    /// Attempts to convert an input line into a valid shipment.
    /// Returns null if the line does not match the expected format or values.
    /// </summary>
    public Shipment? Parse(string line)
    {
        string[] parts = line.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 3)
        {
            return null;
        }

        // Require the exact YYYY-MM-DD format instead of accepting other date formats.
        if (!DateOnly.TryParseExact(
                parts[0],
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateOnly date))
        {
            return null;
        }

        if (!Enum.TryParse(parts[1], ignoreCase: false, out PackageSize packageSize) ||
            !Enum.IsDefined(packageSize) ||
            Enum.GetName(packageSize) != parts[1])
        {
            return null;
        }

        if (!Enum.TryParse(parts[2], ignoreCase: false, out Provider provider) ||
            !Enum.IsDefined(provider) ||
            Enum.GetName(provider) != parts[2])
        {
            return null;
        }

        return new Shipment
        {
            Date = date,
            PackageSize = packageSize,
            Provider = provider
        };
    }
}