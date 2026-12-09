using ShoppingCart.DiscountPolicies;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.DiscountPolicies;

public class BestPlusStackableDiscountPolicyTests
{
    private readonly BestPlusStackableDiscountPolicy _policy = new();

    [Fact]
    public void Apply_NoDiscounts_ReturnsBasePrice()
    {
        Assert.Equal(100m, _policy.Apply(100m, []));
    }

    [Fact]
    public void Apply_MultipleNonStackableDiscounts_TakesHighestOnly()
    {
        var discounts = new[]
        {
            new AppliedDiscount(0.10m, IsStackable: false),
            new AppliedDiscount(0.60m, IsStackable: false)
        };

        Assert.Equal(40m, _policy.Apply(100m, discounts));
    }

    [Fact]
    public void Apply_NonStackablePlusStackable_AddsStackableToBestNonStackable()
    {
        var discounts = new[]
        {
            new AppliedDiscount(0.10m, IsStackable: false),
            new AppliedDiscount(0.60m, IsStackable: false),
            new AppliedDiscount(0.05m, IsStackable: true)
        };

        // Best non-stackable (60%) + stackable (5%) = 65% off -> pay 35%
        Assert.Equal(35m, _policy.Apply(100m, discounts));
    }

    [Fact]
    public void Apply_StackableOnly_SumsAllStackableRates()
    {
        var discounts = new[]
        {
            new AppliedDiscount(0.05m, IsStackable: true),
            new AppliedDiscount(0.10m, IsStackable: true)
        };

        Assert.Equal(85m, _policy.Apply(100m, discounts));
    }

    [Fact]
    public void Apply_CombinedRatesExceed100Percent_ClampsAtZero()
    {
        var discounts = new[]
        {
            new AppliedDiscount(0.90m, IsStackable: false),
            new AppliedDiscount(0.15m, IsStackable: true)
        };

        Assert.Equal(0m, _policy.Apply(100m, discounts));
    }
}
