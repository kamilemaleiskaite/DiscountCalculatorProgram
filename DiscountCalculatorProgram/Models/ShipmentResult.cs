/// <summary>
/// Represents the pricing result of a processed shipment.
/// </summary>
public class ShipmentResult
{
    /// <summary>
    /// Initializes a new shipment result.
    /// </summary>
    public ShipmentResult(
        Shipment shipment,
        decimal originalPrice,
        decimal discount)
    {
        Shipment = shipment;
        OriginalPrice = originalPrice;
        Discount = discount;
    }

    /// <summary>
    /// Gets the shipment associated with this result.
    /// </summary>
    public Shipment Shipment { get; }

    /// <summary>
    /// Gets the price before discounts.
    /// </summary>
    public decimal OriginalPrice { get; }

    /// <summary>
    /// Gets the discount applied to the shipment.
    /// </summary>
    public decimal Discount { get; }

    /// <summary>
    /// Gets the final price after applying the discount.
    /// </summary>
    public decimal FinalPrice => OriginalPrice - Discount;
}