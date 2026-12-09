# ShoppingCartCodeChallenge

A .NET 10 shopping cart coding challenge solution.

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
