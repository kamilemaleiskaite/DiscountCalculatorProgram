using Xunit;

/// <summary>
/// End-to-end tests of the whole pipeline: input lines in, output lines out.
/// </summary>
public class ShipmentProcessorTests
{
    // The sample input and expected output from the assignment.
    private const string SampleInput = """
        2015-02-01 S MR
        2015-02-02 S MR
        2015-02-03 L LP
        2015-02-05 S LP
        2015-02-06 S MR
        2015-02-06 L LP
        2015-02-07 L MR
        2015-02-08 M MR
        2015-02-09 L LP
        2015-02-10 L LP
        2015-02-10 S MR
        2015-02-10 S MR
        2015-02-11 L LP
        2015-02-12 M MR
        2015-02-13 M LP
        2015-02-15 S MR
        2015-02-17 L LP
        2015-02-17 S MR
        2015-02-24 L LP
        2015-02-29 CUSPS
        2015-03-01 S MR
        """;

    private const string SampleExpectedOutput = """
        2015-02-01 S MR 1.50 0.50
        2015-02-02 S MR 1.50 0.50
        2015-02-03 L LP 6.90 -
        2015-02-05 S LP 1.50 -
        2015-02-06 S MR 1.50 0.50
        2015-02-06 L LP 6.90 -
        2015-02-07 L MR 4.00 -
        2015-02-08 M MR 3.00 -
        2015-02-09 L LP 0.00 6.90
        2015-02-10 L LP 6.90 -
        2015-02-10 S MR 1.50 0.50
        2015-02-10 S MR 1.50 0.50
        2015-02-11 L LP 6.90 -
        2015-02-12 M MR 3.00 -
        2015-02-13 M LP 4.90 -
        2015-02-15 S MR 1.50 0.50
        2015-02-17 L LP 6.90 -
        2015-02-17 S MR 1.90 0.10
        2015-02-24 L LP 6.90 -
        2015-02-29 CUSPS Ignored
        2015-03-01 S MR 1.50 0.50
        """;

    private static ShipmentProcessor CreateProcessor()
    {
        PriceCalculator priceCalculator = new();

        List<IDiscountRule> rules =
        [
            new SmallPackageDiscountRule(priceCalculator),
            new ThirdLargeShipmentDiscountRule()
        ];

        return new ShipmentProcessor(
            new ShipmentParser(),
            priceCalculator,
            new DiscountCalculator(rules, new DiscountContext()),
            new OutputFormatter());
    }

    private static string[] SplitLines(string text) =>
        text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void Process_SampleInput_MatchesExpectedOutput()
    {
        string[] actual = CreateProcessor().Process(SplitLines(SampleInput)).ToArray();

        Assert.Equal(SplitLines(SampleExpectedOutput), actual);
    }

    [Fact]
    public void Process_InvalidLine_IsEchoedWithIgnored()
    {
        string[] actual = CreateProcessor()
            .Process(["2015-02-29 CUSPS", "2015-02-30 S MR", "not a shipment"])
            .ToArray();

        Assert.Equal(
            ["2015-02-29 CUSPS Ignored", "2015-02-30 S MR Ignored", "not a shipment Ignored"],
            actual);
    }

    [Fact]
    public void Process_BlankLine_IsOutputAsIgnored()
    {
        string[] actual = CreateProcessor().Process(["", "   "]).ToArray();

        Assert.Equal(["Ignored", "Ignored"], actual);
    }

    [Fact]
    public void Process_InvalidLine_DoesNotAffectDiscountCounters()
    {
        // The ignored line sits between two valid large LP shipments and
        // must not count towards the "third shipment of the month".
        string[] actual = CreateProcessor().Process(
        [
            "2015-02-01 L LP",
            "2015-02-02 L XX",
            "2015-02-03 L LP",
            "2015-02-04 L LP"
        ]).ToArray();

        Assert.Equal("2015-02-04 L LP 0.00 6.90", actual[3]);
    }

    [Fact]
    public void Process_EmptyInput_ProducesNoOutput()
    {
        Assert.Empty(CreateProcessor().Process([]));
    }
}