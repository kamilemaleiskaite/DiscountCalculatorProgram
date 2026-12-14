using DiscountCalculatorProgram.Enums;
using Xunit;

public class SmallPackageDiscountRuleTests
{
    private readonly PriceCalculator priceCalculator = new PriceCalculator();

    [Theory]
    [InlineData(Provider.LP, 1.50, 0.00)]
    [InlineData(Provider.MR, 2.00, 0.50)]
    public void CalculateDiscount_SmallShipment_ReturnsCorrectDiscount(
        Provider provider,
        decimal originalPrice,
        decimal expectedDiscount)
    {
        SmallPackageDiscountRule rule =
            new SmallPackageDiscountRule(priceCalculator);

        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.S,
            Provider = provider
        };

        decimal discount = rule.CalculateDiscount(
            shipment,
            originalPrice,
            new DiscountContext());

        Assert.Equal(expectedDiscount, discount);
    }

    [Fact]
    public void CalculateDiscount_NonSmallShipment_ReturnsZero()
    {
        SmallPackageDiscountRule rule =
            new SmallPackageDiscountRule(priceCalculator);

        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.L,
            Provider = Provider.MR
        };

        decimal discount = rule.CalculateDiscount(
            shipment,
            4.00m,
            new DiscountContext());

        Assert.Equal(0m, discount);
    }
}