/// <summary>
/// Runs the whole pipeline for a list of input lines: parse, price, discount, format.
/// Lives outside Program.cs so the complete flow can be covered by unit tests.
/// </summary>
public class ShipmentProcessor(
    ShipmentParser parser,
    PriceCalculator priceCalculator,
    DiscountCalculator discountCalculator,
    OutputFormatter formatter)
{
    private const string IgnoredMarker = "Ignored";

    /// <summary>
    /// Converts input lines into output lines, one per input line, in the same order.
    /// Order matters because the discount rules depend on it (for example, "the third
    /// shipment of the month").
    /// </summary>
    public IEnumerable<string> Process(IEnumerable<string> lines)
    {
        foreach (string line in lines)
        {
            Shipment? shipment = parser.Parse(line);

            if (shipment is null)
            {
                // Invalid lines are echoed with the marker and do not touch any
                // counter or total, so they cannot influence later discounts.
                yield return FormatIgnored(line);
                continue;
            }

            decimal originalPrice = priceCalculator.GetPrice(shipment);
            decimal discount = discountCalculator.CalculateDiscount(shipment, originalPrice);

            yield return formatter.Format(new ShipmentResult(shipment, originalPrice, discount));
        }
    }

    private static string FormatIgnored(string line)
    {
        string trimmed = line.Trim();

        return trimmed.Length == 0
            ? IgnoredMarker
            : $"{trimmed} {IgnoredMarker}";
    }
}