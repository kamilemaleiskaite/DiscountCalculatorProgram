/// <summary>
/// Calculates and applies shipment discounts while enforcing the monthly discount limit.
/// </summary>
/// <remarks>
/// For every shipment the discounts of all rules are summed, then capped twice:
/// first at the shipment price (a shipment can never cost less than zero), then at
/// the remaining monthly allowance (a discount that does not fit is applied partially).
/// </remarks>
/// <param name="discountRules">The rules to apply to every shipment.</param>
/// <param name="context">Shared state holding monthly counters and discount totals.</param>
/// <param name="monthlyDiscountLimit">The most that can be discounted in one calendar month.</param>
public class DiscountCalculator(
    IEnumerable<IDiscountRule> discountRules,
    DiscountContext context,
    decimal monthlyDiscountLimit = DiscountCalculator.DefaultMonthlyDiscountLimit)
{
    /// <summary>
    /// The default monthly limit of accumulated discounts, in euros.
    /// </summary>
    public const decimal DefaultMonthlyDiscountLimit = 10.00m;

    /// <summary>
    /// Calculates the total discount for a shipment, respecting the price and the monthly limit.
    /// </summary>
    public decimal CalculateDiscount(Shipment shipment, decimal originalPrice)
    {
        // Never discount more than the shipment costs, even if rules overlap.
        decimal potentialDiscount = Math.Min(
            discountRules.Sum(rule => rule.CalculateDiscount(shipment, originalPrice, context)),
            originalPrice);

        string monthKey = DiscountContext.GetMonthKey(shipment.Date);

        context.MonthlyDiscountTotals.TryGetValue(
            monthKey,
            out decimal totalDiscountSoFar);

        decimal remainingAllowance = monthlyDiscountLimit - totalDiscountSoFar;

        // Partial coverage: when the full discount does not fit, only the remainder is given.
        decimal appliedDiscount = Math.Min(potentialDiscount, remainingAllowance);

        context.MonthlyDiscountTotals[monthKey] = totalDiscountSoFar + appliedDiscount;

        return appliedDiscount;
    }
}