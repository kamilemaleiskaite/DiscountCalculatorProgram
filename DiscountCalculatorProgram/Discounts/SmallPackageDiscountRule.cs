using DiscountCalculatorProgram.Enums;

/// <summary>
/// Ensures that all small shipments are charged at the lowest available price.
/// </summary>
public class SmallPackageDiscountRule(PriceCalculator priceCalculator)
    : IDiscountRule
{
    /// <inheritdoc />
    public decimal CalculateDiscount(
        Shipment shipment,
        decimal originalPrice,
        DiscountContext context)
    {
        if (shipment.PackageSize != PackageSize.S)
        {
            return 0m;
        }

        decimal lowestPrice = priceCalculator.GetLowestPrice(PackageSize.S);

        return originalPrice - lowestPrice;
    }
}