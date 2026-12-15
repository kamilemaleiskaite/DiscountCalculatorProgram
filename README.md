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


### Discount Rules

1. **Small packages:** All small packages (S) are charged at the lowest available provider price. The difference between the original price and the lowest price is applied as a discount.
2. **Third large LP shipment:** The third large (L) shipment via LP in a calendar month is free. Only that one shipment is free; later ones are charged normally until the next month.
3. **Monthly discount limit:** Accumulated discounts cannot exceed €10 per calendar month. If the remaining allowance is smaller than a discount, only the remainder is applied (a partial discount, e.g. €0.10 instead of €0.50).

All discounts count towards the monthly €10 limit.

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
- Invalid input lines are printed as the original line followed by `Ignored` (for example `2015-02-29 CUSPS Ignored`).

## Project Structure

- `Models/` – Shipment and shipment result models.
- `Enums/` – Package sizes and delivery providers.
- `Parsing/` – Input parsing and validation.
- `Pricing/` – Original shipment price calculations.
- `Discounts/` – Discount rules, shared context and discount calculation.
- `Formatting/` – Output formatting.
- `Processing/` – Shipment processing.
- `Program.cs` – Application entry point.
- `input.txt` – Sample input transactions.
- `DiscountCalculatorProgram.Tests/` – Unit tests.


## Requirements

- .NET 9 SDK

## Running the Application

By default `input.txt` is used:

```bash
dotnet run --project DiscountCalculatorProgram
```

A different input file can be passed as an argument:

```bash
dotnet run --project DiscountCalculatorProgram -- path/to/other-input.txt
```

## Design decisions and assumptions

- Rules are independent and summed. The calculator then caps the sum at the shipment price and
  at the remaining monthly allowance. Rule order therefore does not matter. Trade-off: two rules
  discounting the same part of a price would stack, which is why the price cap exists.
- State (large LP shipment count and discount total per month) lives in `DiscountContext`, keyed
  by `yyyy-MM`, so the same month of different years never shares a counter or a limit.
- The third-shipment rule is stateful: it must be called once per valid shipment, in input
  order. The calculator guarantees this.
- Input is assumed to be sorted by date. "Third" means third in the file for that month.
- Invalid lines are echoed with `Ignored` and do not change any counter or total.
- Money uses `decimal`, formatted with the invariant culture.
- Parsing is strict: exact `yyyy-MM-dd` date, case-sensitive size and provider codes.


## Running Tests

Run all tests from the repository root:

```bash
dotnet test DiscountCalculatorProgram.sln
```

The test project uses xUnit and covers parsing, pricing, discount rules and monthly discount limits.
