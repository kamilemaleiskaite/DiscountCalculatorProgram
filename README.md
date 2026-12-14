# Shipment Discount Calculator

A C# console application that processes shipment transactions, calculates delivery prices, applies discount rules and enforces a monthly discount limit.

## Features

- Reads shipment transactions from `input.txt`.
- Validates input dates, package sizes and delivery providers.
- Calculates shipment prices based on package size and provider.
- Applies configurable discount rules.
- Tracks discounts separately for each calendar month.
- Limits total monthly discounts to €10.
- Ignores invalid input lines.
- Includes unit tests using xUnit.

## Pricing

| Package size | LP | MR |
|---|---:|---:|
| S | €1.50 | €2.00 |
| M | €4.90 | €3.00 |
| L | €6.90 | €4.00 |


## Discount Rules

- **Small package discount:** Small shipments sent through MR receive a discount equal to the difference between the MR price and the lowest available small-package price.
- **Third large LP shipment:** The third large (L) shipment sent through LP in each calendar month is free. This discount is available only once per month.
- **Monthly discount limit:** The total discount applied to each shipment month cannot exceed €10. If only part of the remaining monthly allowance is available, the discount is reduced accordingly.

Invalid transactions are ignored and do not affect discount calculations or shipment counters.

## Input Format

Each line in `input.txt` must contain:

`YYYY-MM-DD PACKAGE_SIZE PROVIDER`

Where:
- `YYYY-MM-DD` is the shipment date.
- `PACKAGE_SIZE` is S, M or L.
- `PROVIDER` is LP or MR.

Example:

```text
2026-01-01 S LP
2026-01-02 L MR
2026-01-03 L LP
```

Multiple spaces and tabs between values are supported.


## Output Format

Each valid shipment is printed using the following format:

`DATE PACKAGE_SIZE PROVIDER REDUCED_PRICE DISCOUNT`

- Prices are displayed with two decimal places.
- `REDUCED_PRICE` is the original price minus the applied discount.
- `DISCOUNT` shows the applied discount, or `-` when no discount was applied.
- Invalid input lines are printed as `Ignored`.


## Project Structure

- `Models/` – Shipment and shipment result models.
- `Enums/` – Package sizes and delivery providers.
- `Parsing/` – Input parsing and validation.
- `Pricing/` – Original shipment price calculations.
- `Discounts/` – Discount rules, shared context and discount calculation.
- `Formatting/` – Output formatting.
- `Program.cs` – Application entry point.
- `input.txt` – Sample input transactions.
- `DiscountCalculatorProgram.Tests/` – Unit tests.

## Requirements

- .NET 9 SDK

## Running the Application

From the repository root:

```bash
dotnet run --project DiscountCalculatorProgram
```

The application reads `input.txt` from the output directory, so it can also be launched from a different working directory.

## Running Tests

Run all tests from the repository root:

```bash
dotnet test DiscountCalculatorProgram.sln
```

The test project uses xUnit and covers parsing, pricing, discount rules and monthly discount limits.
