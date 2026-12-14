using DiscountCalculatorProgram.Enums;
using Xunit;

public class ShipmentParserTests
{
    private readonly ShipmentParser parser = new ShipmentParser();

    [Fact]
    public void Parse_ValidInput_ReturnsShipment()
    {
        Shipment? shipment = parser.Parse("2026-01-01 S LP");

        Assert.NotNull(shipment);
        Assert.Equal(new DateOnly(2026, 1, 1), shipment.Date);
        Assert.Equal(PackageSize.S, shipment.PackageSize);
        Assert.Equal(Provider.LP, shipment.Provider);
    }
    [Fact]
    public void Parse_WhitespaceBetweenValues_ReturnsShipment()
    {
        Shipment? shipment = parser.Parse("2026-01-01\tS   LP");

        Assert.NotNull(shipment);
        Assert.Equal(PackageSize.S, shipment.PackageSize);
        Assert.Equal(Provider.LP, shipment.Provider);
    }
    [Fact]
    public void Parse_LeapDayInLeapYear_ReturnsShipment()
    {
        Shipment? shipment = parser.Parse("2024-02-29 S LP");

        Assert.NotNull(shipment);
        Assert.Equal(new DateOnly(2024, 2, 29), shipment.Date);
    }

    [Theory]
    [InlineData("invalid input")]
    [InlineData("2026-01-01 X LP")]
    [InlineData("2026-01-01 S XX")]
    [InlineData("2026-13-01 L LP")]
    [InlineData("2026-01-01")]
    [InlineData("2026-01-01 S LP extra")]
    [InlineData("2026-01-01 s LP")]
    [InlineData("2026-01-01 S lp")]
    [InlineData("2026-01-01 1 LP")]
    [InlineData("2026-02-29 S LP")]
    public void Parse_InvalidInput_ReturnsNull(string input)
    {
        Shipment? shipment = parser.Parse(input);

        Assert.Null(shipment);
    }
}