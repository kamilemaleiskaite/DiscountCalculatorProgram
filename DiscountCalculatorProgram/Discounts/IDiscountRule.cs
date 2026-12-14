/// <summary>
/// Defines a common contract for all shipment discount rules.
/// </summary>
public interface IDiscountRule
{
    /// <summary>
    /// Calculates the potential discount for a shipment.
    /// </summary>
    /// <param name="shipment">The shipment being processed.</param>
    /// <param name="originalPrice">The shipment price before discounts.</param>
    /// <param name="context">Shared information required by discount rules.</param>
    /// <returns>The potential discount amount.</returns>
    decimal CalculateDiscount(
        Shipment shipment,
        decimal originalPrice,
        DiscountContext context);
}