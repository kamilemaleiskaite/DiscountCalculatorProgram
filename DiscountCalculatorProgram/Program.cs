string filePath = Path.Combine(AppContext.BaseDirectory, "input.txt");

string[] lines = File.ReadAllLines(filePath);

ShipmentParser parser = new ShipmentParser();
PriceCalculator priceCalculator = new PriceCalculator();
DiscountContext context = new DiscountContext();

List<IDiscountRule> discountRules =
[
    new SmallPackageDiscountRule(priceCalculator),
    new ThirdLargeShipmentDiscountRule()
];

DiscountCalculator discountCalculator =
    new DiscountCalculator(discountRules, context);

OutputFormatter formatter = new OutputFormatter();

foreach (string line in lines)
{
    Shipment? shipment = parser.Parse(line);

    if (shipment == null)
    {
        Console.WriteLine("Ignored");
        continue;
    }

    decimal originalPrice = priceCalculator.GetPrice(shipment);

    decimal discount = discountCalculator.CalculateDiscount(
        shipment,
        originalPrice);

    ShipmentResult result = new ShipmentResult(
        shipment,
        originalPrice,
        discount);

    Console.WriteLine(formatter.Format(result));
}