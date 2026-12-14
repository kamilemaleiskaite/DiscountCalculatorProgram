
using DiscountCalculatorProgram.Enums;

public class OutputFormatterTests
{
    private readonly OutputFormatter formatter = new OutputFormatter();

    [Fact]
    public void Format_ShipmentWithoutDiscount_ReturnsCorrectOutput()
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

        Assert.Equal("2026-01-01 L MR 4.00 0.00 4.00", output);
    }

    [Fact]
    public void Format_ShipmentWithPartialDiscount_ReturnsCorrectOutput()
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

        Assert.Equal("2026-01-02 S MR 2.00 0.50 1.50", output);
    }

    [Fact]
    public void Format_FreeShipment_ReturnsZeroFinalPrice()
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

        Assert.Equal("2026-01-03 L LP 6.90 6.90 0.00", output);
    }

    [Fact]
    public void Format_UsesTwoDecimalPlaces()
    {
        Shipment shipment = new Shipment
        {
            Date = new DateOnly(2026, 1, 4),
            PackageSize = PackageSize.M,
            Provider = Provider.MR
        };

        ShipmentResult result = new ShipmentResult(
            shipment,
            3m,
            0m);

        string output = formatter.Format(result);

        Assert.Equal("2026-01-04 M MR 3.00 0.00 3.00", output);
    }
}
