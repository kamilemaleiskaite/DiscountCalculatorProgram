using DiscountCalculatorProgram.Enums;

/// <summary>
/// Makes the third large shipment through LP free once per calendar month.
/// </summary>
public class ThirdLargeShipmentDiscountRule : IDiscountRule
{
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

        return shipmentCount == 3 ? originalPrice : 0m;
    }
}
