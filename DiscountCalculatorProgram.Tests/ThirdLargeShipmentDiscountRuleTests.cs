
using DiscountCalculatorProgram.Enums;
using Xunit;

public class ThirdLargeShipmentDiscountRuleTests
{
    [Fact]
    public void CalculateDiscount_ThirdLargeLpShipment_IsFreeOnlyOncePerMonth()
    {
        ThirdLargeShipmentDiscountRule rule =
            new ThirdLargeShipmentDiscountRule();

        DiscountContext context = new DiscountContext();

        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.L,
            Provider = Provider.LP
        };

        Assert.Equal(0m, rule.CalculateDiscount(shipment, 6.90m, context));
        Assert.Equal(0m, rule.CalculateDiscount(shipment, 6.90m, context));
        Assert.Equal(6.90m, rule.CalculateDiscount(shipment, 6.90m, context));

        // The sixth shipment must not receive another free-shipment discount.
        Assert.Equal(0m, rule.CalculateDiscount(shipment, 6.90m, context));
        Assert.Equal(0m, rule.CalculateDiscount(shipment, 6.90m, context));
        Assert.Equal(0m, rule.CalculateDiscount(shipment, 6.90m, context));
    }

    [Fact]
    public void CalculateDiscount_MrLargeShipment_DoesNotAffectLpCounter()
    {
        ThirdLargeShipmentDiscountRule rule =
            new ThirdLargeShipmentDiscountRule();

        DiscountContext context = new DiscountContext();

        Shipment lpShipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.L,
            Provider = Provider.LP
        };

        Shipment mrShipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 2),
            PackageSize = PackageSize.L,
            Provider = Provider.MR
        };

        rule.CalculateDiscount(lpShipment, 6.90m, context);
        rule.CalculateDiscount(mrShipment, 4.00m, context);
        rule.CalculateDiscount(lpShipment, 6.90m, context);

        decimal discount = rule.CalculateDiscount(
            lpShipment,
            6.90m,
            context);

        Assert.Equal(6.90m, discount);
    }

    [Fact]
    public void CalculateDiscount_NewMonth_AllowsAnotherFreeShipment()
    {
        ThirdLargeShipmentDiscountRule rule =
            new ThirdLargeShipmentDiscountRule();

        DiscountContext context = new DiscountContext();

        Shipment januaryShipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.L,
            Provider = Provider.LP
        };

        Shipment februaryShipment = new Shipment
        {
            Date = new DateOnly(2026, 2, 1),
            PackageSize = PackageSize.L,
            Provider = Provider.LP
        };

        for (int i = 0; i < 3; i++)
        {
            rule.CalculateDiscount(januaryShipment, 6.90m, context);
        }

        Assert.Equal(0m, rule.CalculateDiscount(februaryShipment, 6.90m, context));
        Assert.Equal(0m, rule.CalculateDiscount(februaryShipment, 6.90m, context));
        Assert.Equal(6.90m, rule.CalculateDiscount(februaryShipment, 6.90m, context));
    }
}
