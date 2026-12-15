// The input file can be passed as the first argument; by default 'input.txt'
// (copied next to the executable at build time) is used.
string filePath = args.Length > 0
    ? args[0]
    : Path.Combine(AppContext.BaseDirectory, "input.txt");

if (!File.Exists(filePath))
{
    Console.Error.WriteLine($"Input file not found: {filePath}");
    return 1;
}

PriceCalculator priceCalculator = new();

// To add a new discount rule, implement IDiscountRule and add it to this list.
List<IDiscountRule> discountRules =
[
    new SmallPackageDiscountRule(priceCalculator),
    new ThirdLargeShipmentDiscountRule()
];

ShipmentProcessor processor = new(
    new ShipmentParser(),
    priceCalculator,
    new DiscountCalculator(discountRules, new DiscountContext()),
    new OutputFormatter());

foreach (string outputLine in processor.Process(File.ReadLines(filePath)))
{
    Console.WriteLine(outputLine);
}

return 0;