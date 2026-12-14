using DiscountCalculatorProgram.Enums;

/// <summary>
/// Calculates the original shipment prices.
/// </summary>
public class PriceCalculator
{
    /// <summary>
    /// Gets the original price for a shipment based on its size and provider.
    /// </summary>
    public decimal GetPrice(Shipment shipment)
    {
        return (shipment.PackageSize, shipment.Provider) switch
        {
            (PackageSize.S, Provider.LP) => 1.50m,
            (PackageSize.M, Provider.LP) => 4.90m,
            (PackageSize.L, Provider.LP) => 6.90m,

            (PackageSize.S, Provider.MR) => 2.00m,
            (PackageSize.M, Provider.MR) => 3.00m,
            (PackageSize.L, Provider.MR) => 4.00m,

            _ => throw new ArgumentException("Unsupported shipment type.")
        };
    }

    /// <summary>
    /// Gets the lowest available price for a given package size.
    /// </summary>
    public decimal GetLowestPrice(PackageSize packageSize)
    {
        return Enum.GetValues<Provider>()
            .Min(provider => GetPrice(new Shipment
            {
                PackageSize = packageSize,
                Provider = provider
            }));
    }
}