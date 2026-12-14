using DiscountCalculatorProgram.Enums;
/// <summary>
/// Represents a single shipment transaction.
/// </summary>
public class Shipment
{
    /// <summary>
    /// Gets the date when the shipment was created.
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Gets the size of the shipment package.
    /// </summary>
    public PackageSize PackageSize { get; set; }

    /// <summary>
    /// Gets the delivery provider responsible for the shipment.
    /// </summary>
    public Provider Provider { get; set; }
}