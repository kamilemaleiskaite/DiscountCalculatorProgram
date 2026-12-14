/// <summary>
/// Calculates and applies shipment discounts while enforcing the monthly discount limit.
/// </summary>
public class DiscountCalculator
{
    private const decimal MonthlyDiscountLimit = 10.00m;

    private readonly IEnumerable<IDiscountRule> discountRules;
    private readonly DiscountContext context;

    /// <summary>
    /// Initializes the calculator with the available discount rules and shared context.
    /// </summary>
    public DiscountCalculator(
        IEnumerable<IDiscountRule> discountRules,
        DiscountContext context)
    {
        this.discountRules = discountRules;
        this.context = context;
    }

    /// <summary>
    /// Calculates the total discount for a shipment, respecting the monthly limit.
    /// </summary>
    public decimal CalculateDiscount(Shipment shipment, decimal originalPrice)
    {
        decimal potentialDiscount = discountRules.Sum(rule =>
            rule.CalculateDiscount(shipment, originalPrice, context));

        string monthKey = DiscountContext.GetMonthKey(shipment.Date);

        context.MonthlyDiscountTotals.TryGetValue(
            monthKey,
            out decimal totalDiscountSoFar);

        decimal remainingAllowance = MonthlyDiscountLimit - totalDiscountSoFar;

        decimal appliedDiscount = Math.Min(potentialDiscount, remainingAllowance);

        context.MonthlyDiscountTotals[monthKey] =
            totalDiscountSoFar + appliedDiscount;

        return appliedDiscount;
    }
}