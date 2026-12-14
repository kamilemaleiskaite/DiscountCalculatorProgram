using DiscountCalculatorProgram.Enums;

/// <summary>
/// Makes the third large shipment through LP free once per calendar month.
/// </summary>
public class ThirdLargeShipmentDiscountRule : IDiscountRule
{
    private readonly HashSet<string> monthsWithFreeShipment = new();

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

        int shipmentCount = context.LargeShipmentCounts
            .GetValueOrDefault(monthKey) + 1;

        context.LargeShipmentCounts[monthKey] = shipmentCount;

        if (shipmentCount == 3 &&
            monthsWithFreeShipment.Add(monthKey))
        {
            return originalPrice;
        }

        return 0m;
    }
}