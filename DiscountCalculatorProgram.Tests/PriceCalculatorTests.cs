using DiscountCalculatorProgram.Enums;
using Xunit;

public class PriceCalculatorTests
{
    private readonly PriceCalculator calculator = new PriceCalculator();

    [Theory]
    [InlineData(PackageSize.S, Provider.LP, 1.50)]
    [InlineData(PackageSize.M, Provider.LP, 4.90)]
    [InlineData(PackageSize.L, Provider.LP, 6.90)]
    [InlineData(PackageSize.S, Provider.MR, 2.00)]
    [InlineData(PackageSize.M, Provider.MR, 3.00)]
    [InlineData(PackageSize.L, Provider.MR, 4.00)]
    public void GetPrice_ReturnsCorrectPrice(
        PackageSize size,
        Provider provider,
        decimal expectedPrice)
    {
        Shipment shipment = new Shipment
        {
            PackageSize = size,
            Provider = provider
        };

        decimal actualPrice = calculator.GetPrice(shipment);

        Assert.Equal(expectedPrice, actualPrice);
    }

    [Theory]
    [InlineData(PackageSize.S, 1.50)]
    [InlineData(PackageSize.M, 3.00)]
    [InlineData(PackageSize.L, 4.00)]
    public void GetLowestPrice_ReturnsLowestAvailablePrice(
        PackageSize size,
        decimal expectedPrice)
    {
        decimal actualPrice = calculator.GetLowestPrice(size);

        Assert.Equal(expectedPrice, actualPrice);
    }
}