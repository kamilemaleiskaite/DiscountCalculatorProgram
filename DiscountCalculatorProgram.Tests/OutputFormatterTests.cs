
using DiscountCalculatorProgram.Enums;
using Xunit;

public class OutputFormatterTests
{
    private readonly OutputFormatter formatter = new OutputFormatter();

    [Fact]
    public void Format_NoDiscount_DisplaysDash()
    {
        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 1),
            PackageSize = PackageSize.L,
            Provider = Provider.MR
        };

        ShipmentResult result = new ShipmentResult(
            shipment,
            4.00m,
            0.00m);

        string output = formatter.Format(result);

        Assert.Equal("2026-01-01 L MR 4.00 -", output);
    }

    [Fact]
    public void Format_PartialDiscount_DisplaysReducedPriceAndDiscount()
    {
        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 2),
            PackageSize = PackageSize.S,
            Provider = Provider.MR
        };

        ShipmentResult result = new ShipmentResult(
            shipment,
            2.00m,
            0.50m);

        string output = formatter.Format(result);

        Assert.Equal("2026-01-02 S MR 1.50 0.50", output);
    }

    [Fact]
    public void Format_FreeShipment_DisplaysZeroReducedPrice()
    {
        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 3),
            PackageSize = PackageSize.L,
            Provider = Provider.LP
        };

        ShipmentResult result = new ShipmentResult(
            shipment,
            6.90m,
            6.90m);

        string output = formatter.Format(result);

        Assert.Equal("2026-01-03 L LP 0.00 6.90", output);
    }

    [Fact]
    public void Format_PricesWithWholeAmounts_DisplaysTwoDecimalPlaces()
    {
        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 4),
            PackageSize = PackageSize.M,
            Provider = Provider.MR
        };

        ShipmentResult result = new ShipmentResult(
            shipment,
            3.00m,
            0.00m);

        string output = formatter.Format(result);

        Assert.Equal("2026-01-04 M MR 3.00 -", output);
    }
}
