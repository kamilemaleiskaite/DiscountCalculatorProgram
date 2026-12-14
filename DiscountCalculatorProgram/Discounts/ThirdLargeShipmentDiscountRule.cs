using DiscountCalculatorProgram.Enums;

/// <summary>
/// Makes every third large shipment through LP free within each calendar month.
/// </summary>
public class ThirdLargeShipmentDiscountRule : IDiscountRule
{
    /// <inheritdoc />
    public decimal CalculateDiscount(
        Shipment shipment,
        decimal originalPrice,
        DiscountContext context)
    {
        if (shipment.PackageSize != PackageSize.L ||
            shipment.Provider != Provider.LP)
        {
            return 0m;
        }

        string monthKey = DiscountContext.GetMonthKey(shipment.Date);

        context.LargeShipmentCounts.TryGetValue(monthKey, out int shipmentCount);

        shipmentCount++;
        context.LargeShipmentCounts[monthKey] = shipmentCount;

        return shipmentCount % 3 == 0 ? originalPrice : 0m;
    }
}