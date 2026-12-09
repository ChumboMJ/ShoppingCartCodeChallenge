using Microsoft.Extensions.DependencyInjection;
using ShoppingCart.DiscountPolicies;
using ShoppingCart.Enums;
using ShoppingCart.Extensions;
using ShoppingCart.Helpers;
using ShoppingCart.Interfaces;
using ShoppingCart.Models;
using ShoppingCart.Services;

namespace ShoppingCart.Tests.Services;

public class CheckoutCalculatorTests
{
    private static ICheckoutCalculator CreateConfiguredCalculator()
    {
        using var provider = new ServiceCollection()
            .AddShoppingCartServices()
            .BuildServiceProvider();

        return provider.GetRequiredService<ICheckoutCalculator>();
    }

    [Fact]
    public void ChristmasShopping_MatchesOriginalBaselineCalculations()
    {
        var calculator = CreateConfiguredCalculator();
        var cart = new[]
        {
            CartItem.CreateUnitPricedItem("Lights", ProductCategory.Christmas, 5.99m, 10),
            CartItem.CreateUnitPricedItem("Tree", ProductCategory.Christmas, 169m, 1),
            CartItem.CreateUnitPricedItem("Ornaments", ProductCategory.Christmas, 8m, 15)
        };

        var beforeChristmas = calculator.Calculate(cart, new CheckoutContext(new DateTime(2020, 11, 30)));
        var afterChristmas = calculator.Calculate(cart, new CheckoutContext(new DateTime(2020, 12, 30)));

        Assert.Equal(348.90m, beforeChristmas);
        Assert.Equal(34.89m, afterChristmas);
    }

    [Fact]
    public void BuyingFood_MatchesOriginalBaselineCalculations()
    {
        var calculator = CreateConfiguredCalculator();
        var cart = new[]
        {
            CartItem.CreateWeightPricedItem("Apple", ProductCategory.Food, 3.27m, 0.79m),
            CartItem.CreateWeightPricedItem("Scallop", ProductCategory.Food, 18m, 1.5m),
            CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1),
            CartItem.CreateWeightPricedItem("Ground Beef", ProductCategory.Food, 7.99m, 1.5m),
            CartItem.CreateUnitPricedItem("Red Wine", ProductCategory.Food, 25.99m, 1)
        };

        var regularTotal = calculator.Calculate(cart, new CheckoutContext(new DateTime(2020, 11, 30)));
        var seniorHourTotal = calculator.Calculate(
            cart,
            new CheckoutContext(new DateTime(2020, 11, 30, 7, 11, 0), CustomerGroup.Senior));

        Assert.Equal(74.5483m, regularTotal);
        Assert.Equal(67.09347m, seniorHourTotal);
    }

    [Fact]
    public void FirstResponderHolidayShopping_StacksFirstResponderWithChristmasDiscount()
    {
        var calculator = CreateConfiguredCalculator();
        var cart = new[]
        {
            CartItem.CreateUnitPricedItem("Wreath", ProductCategory.Christmas, 24.99m, 2),
            CartItem.CreateUnitPricedItem("Stockings", ProductCategory.Christmas, 9.99m, 4),
            CartItem.CreateWeightPricedItem("Chicken Breast", ProductCategory.Food, 6.49m, 2.0m),
            CartItem.CreateUnitPricedItem("Sourdough Bread", ProductCategory.Food, 5.99m, 1)
        };
        var dec17 = new DateTime(2020, 12, 17, 14, 0, 0);

        var regularTotal = calculator.Calculate(cart, new CheckoutContext(dec17));
        var firstResponderTotal = calculator.Calculate(
            cart,
            new CheckoutContext(dec17, CustomerGroup.FirstResponder));

        Assert.Equal(54.946m, regularTotal);
        Assert.Equal("$54.95", regularTotal.ToUsd());
        Assert.Equal(49.5005m, firstResponderTotal);
        Assert.Equal("$49.50", firstResponderTotal.ToUsd());
    }

    [Fact]
    public void SeniorFirstResponderDuringSeniorHours_StacksSeniorAndFirstResponderOnFood()
    {
        var calculator = CreateConfiguredCalculator();
        var cart = new[]
        {
            CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 10m, 1)
        };
        var context = new CheckoutContext(
            new DateTime(2020, 11, 30, 7, 30, 0),
            CustomerGroup.Senior | CustomerGroup.FirstResponder);

        // 10% Senior Hour + 5% First Responder = 15% off -> $8.50
        Assert.Equal(8.50m, calculator.Calculate(cart, context));
    }

    [Fact]
    public void Calculate_EmptyCart_ReturnsZero()
    {
        var calculator = CreateConfiguredCalculator();

        Assert.Equal(0m, calculator.Calculate([], new CheckoutContext(new DateTime(2020, 11, 30))));
    }

    [Fact]
    public void Constructor_InvalidArguments_ThrowExpectedExceptions()
    {
        var policy = new BestPlusStackableDiscountPolicy();

        Assert.Throws<ArgumentNullException>(() => new CheckoutCalculator(null!, []));
        Assert.Throws<ArgumentNullException>(() => new CheckoutCalculator(policy, null!));
        Assert.Throws<ArgumentException>(() => new CheckoutCalculator(policy, [null!]));
    }

    [Fact]
    public void Calculate_InvalidArguments_ThrowExpectedExceptions()
    {
        var calculator = new CheckoutCalculator(new BestPlusStackableDiscountPolicy(), []);
        var context = new CheckoutContext(new DateTime(2020, 11, 30));

        Assert.Throws<ArgumentNullException>(() => calculator.Calculate(null!, context));
        Assert.Throws<ArgumentNullException>(() => calculator.Calculate([], null!));
        Assert.Throws<ArgumentException>(() => calculator.Calculate([null!], context));
    }
}
