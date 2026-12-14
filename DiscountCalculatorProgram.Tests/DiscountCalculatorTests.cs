
using DiscountCalculatorProgram.Enums;
using Xunit;

public class DiscountCalculatorTests
{
    private static DiscountCalculator CreateCalculator(
        out DiscountContext context)
    {
        PriceCalculator priceCalculator = new PriceCalculator();
        context = new DiscountContext();

        List<IDiscountRule> rules =
        [
            new SmallPackageDiscountRule(priceCalculator),
            new ThirdLargeShipmentDiscountRule()
        ];

        return new DiscountCalculator(rules, context);
    }

    [Fact]
    public void CalculateDiscount_SmallMrShipments_AppliesDiscount()
    {
        DiscountCalculator calculator = CreateCalculator(out _);

        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.S,
            Provider = Provider.MR
        };

        decimal discount = calculator.CalculateDiscount(shipment, 2.00m);

        Assert.Equal(0.50m, discount);
    }

    [Fact]
    public void CalculateDiscount_ThirdLargeLpShipment_MakesShipmentFree()
    {
        DiscountCalculator calculator = CreateCalculator(out _);

        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.L,
            Provider = Provider.LP
        };

        calculator.CalculateDiscount(shipment, 6.90m);
        calculator.CalculateDiscount(shipment, 6.90m);

        decimal discount = calculator.CalculateDiscount(shipment, 6.90m);

        Assert.Equal(6.90m, discount);
    }

    [Fact]
    public void CalculateDiscount_MonthlyLimit_AppliesOnlyRemainingAllowance()
    {
        DiscountCalculator calculator = CreateCalculator(out _);

        Shipment smallMrShipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.S,
            Provider = Provider.MR
        };

        // Accumulate €9.50 in discounts.
        for (int i = 0; i < 19; i++)
        {
            calculator.CalculateDiscount(smallMrShipment, 2.00m);
        }

        Shipment largeLpShipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 20),
            PackageSize = PackageSize.L,
            Provider = Provider.LP
        };

        calculator.CalculateDiscount(largeLpShipment, 6.90m);
        calculator.CalculateDiscount(largeLpShipment, 6.90m);

        decimal discount = calculator.CalculateDiscount(
            largeLpShipment,
            6.90m);

        Assert.Equal(0.50m, discount);
    }

    [Fact]
    public void CalculateDiscount_NewMonth_HasSeparateDiscountLimit()
    {
        DiscountCalculator calculator = CreateCalculator(out _);

        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.S,
            Provider = Provider.MR
        };

        // Use the entire January allowance.
        for (int i = 0; i < 20; i++)
        {
            calculator.CalculateDiscount(shipment, 2.00m);
        }

        Shipment februaryShipment = new Shipment
        {
            Date = new DateOnly(2026, 2, 1),
            PackageSize = PackageSize.S,
            Provider = Provider.MR
        };

        decimal discount = calculator.CalculateDiscount(
            februaryShipment,
            2.00m);

        Assert.Equal(0.50m, discount);
    }
}
