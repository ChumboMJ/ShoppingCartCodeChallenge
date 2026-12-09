# ShoppingCartCodeChallenge

A .NET 10 shopping cart coding challenge solution refactored with SOLID principles, Dependency Injection, and 100% unit test coverage.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Getting Started

```bash
# Restore dependencies and build the solution
dotnet build

# Run the application
dotnet run --project ShoppingCart/ShoppingCart.csproj

# Run all unit tests
dotnet test

# Run unit tests with code coverage (Cobertura XML)
dotnet test --collect:"XPlat Code Coverage"
```

## Project Structure

- `ShoppingCart/` — .NET 10 console app refactored with SOLID principles and Dependency Injection (`DiscountRules/`, `DiscountPolicies/`, `Pricing/`, `Models/`, `Enums/`, `Interfaces/`, `Services/`, `Extensions/`, `Helpers/`).
- `ShoppingCart.Tests/` — xUnit test suite mirroring `ShoppingCart/` with Coverlet code coverage.

## Discount Architecture

`CheckoutCalculator` coordinates pricing for each `CartItem` in three decoupled steps:

```text
CartItem.CalculateSubtotal()
        │
        ▼
IEnumerable<IDiscountRule>  ──► each rule returns AppliedDiscount? (Rate, IsStackable)
        │
        ▼
IDiscountPolicy.Apply(...)  ──► combines matching discounts into final item total
```

### Core Concepts

- **Discount Tiers (`SeasonalDiscountTier` & `MonthDay`):**
  Data-driven, yearless calendar windows (`Month` + `Day`) paired with a discount rate between `0` and `1` (e.g., Dec 1–14: 20%, Dec 15–25: 60%, Dec 26–31: 90%). `SeasonalDiscountTier.Contains(DateTime)` handles both normal ranges and year-wrapping ranges (such as Dec 26 through Jan 31), so extending or shifting seasonal promotions is purely a configuration change.
- **Discount Rules (`IDiscountRule`):**
  Single-responsibility promotion classes implementing `AppliedDiscount? Evaluate(CartItem item, CheckoutContext context)`. Each rule inspects the item and checkout context (date/time and `[Flags]` `CustomerGroup`) and returns either an `AppliedDiscount(Rate, IsStackable)` or `null` if it does not apply.
  - `SeasonalDiscountRule` — Applies tiered seasonal rates to a target `ProductCategory` (non-stackable).
  - `SeniorHourDiscountRule` — Applies a discount to one or more `ProductCategory` values for `CustomerGroup.Senior` within a half-open `[startInclusive, endExclusive)` time window (non-stackable).
  - `FirstResponderDiscountRule` — Applies a flat discount across all items for `CustomerGroup.FirstResponder` (stackable).
- **Discount Policies (`IDiscountPolicy`):**
  Encapsulates the business rule for resolving multiple applicable discounts on the same item via `decimal Apply(decimal basePrice, IEnumerable<AppliedDiscount> discounts)`. Separating policies from rules allows stacking behavior to change without modifying any rule or `CheckoutCalculator`.
  - `BestPlusStackableDiscountPolicy` — Picks the highest non-stackable discount, adds all stackable discounts on top, and clamps the total rate to `[0, 1]`.

---

## Extending the System

### Adding a New Discount Rule

1. **Create a rule class** in `ShoppingCart/DiscountRules/` implementing `IDiscountRule`:

   ```csharp
   using ShoppingCart.Enums;
   using ShoppingCart.Interfaces;
   using ShoppingCart.Models;

   namespace ShoppingCart.DiscountRules;

   public sealed class WeekendGeneralDiscountRule : IDiscountRule
   {
       private readonly decimal _discountRate;

       public WeekendGeneralDiscountRule(decimal discountRate)
       {
           if (discountRate < 0m || discountRate > 1m)
               throw new ArgumentOutOfRangeException(nameof(discountRate), "Discount rate must be between 0 and 1.");

           _discountRate = discountRate;
       }

       public AppliedDiscount? Evaluate(CartItem item, CheckoutContext context)
       {
           ArgumentNullException.ThrowIfNull(item);
           ArgumentNullException.ThrowIfNull(context);

           var isWeekend = context.CheckoutDate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

           return item.ProductCategory == ProductCategory.General && isWeekend
               ? new AppliedDiscount(_discountRate, IsStackable: false)
               : null;
       }
   }
   ```

2. **Register the rule in DI** inside `ShoppingCart/Extensions/ServiceCollectionExtensions.cs`. .NET's DI container automatically collects every `IDiscountRule` registration into `IEnumerable<IDiscountRule>` for `CheckoutCalculator`:

   ```csharp
   services.AddSingleton<IDiscountRule>(_ => new WeekendGeneralDiscountRule(0.15m));
   ```

   *(Tip: To modify an existing seasonal promotion—such as extending Christmas clearance into January—you don't need a new class; just update the `SeasonalDiscountTier` list in `ServiceCollectionExtensions.cs`, e.g., changing `new MonthDay(Month.December, 31)` to `new MonthDay(Month.January, 31)`.)*

3. **Add unit tests** in `ShoppingCart.Tests/DiscountRules/` covering matching, non-matching, boundary, and guard cases.

### Adding a New Discount Policy

1. **Create a policy class** in `ShoppingCart/DiscountPolicies/` implementing `IDiscountPolicy`:

   ```csharp
   using ShoppingCart.Interfaces;
   using ShoppingCart.Models;

   namespace ShoppingCart.DiscountPolicies;

   public sealed class CompoundingDiscountPolicy : IDiscountPolicy
   {
       public decimal Apply(decimal basePrice, IEnumerable<AppliedDiscount> discounts)
       {
           ArgumentNullException.ThrowIfNull(discounts);

           return discounts.Aggregate(
               basePrice,
               (price, discount) => price * (1m - Math.Clamp(discount.Rate, 0m, 1m)));
       }
   }
   ```

2. **Swap the policy registration** in `ShoppingCart/Extensions/ServiceCollectionExtensions.cs`:

   ```csharp
   services.AddSingleton<IDiscountPolicy, CompoundingDiscountPolicy>();
   ```

3. **Add unit tests** in `ShoppingCart.Tests/DiscountPolicies/` verifying empty, single, combined, and upper-bound discount scenarios.

---

## Branching & Commit Conventions

This repository follows a Gitflow workflow and [Conventional Commits](https://www.conventionalcommits.org/):

- `main`: Stable release branch.
- `develop`: Active integration branch.
- `feature/<name>`: Feature branches created off `develop`.

Example commit messages:
- `feat(cart): add discount calculation`
- `fix(cart): handle zero-quantity items`
- `test(cart): add unit tests for promo rules`

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.
