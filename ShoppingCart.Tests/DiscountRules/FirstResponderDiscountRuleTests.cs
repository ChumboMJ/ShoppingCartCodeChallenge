using ShoppingCart.DiscountRules;
using ShoppingCart.Enums;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.DiscountRules;

public class FirstResponderDiscountRuleTests
{
    [Fact]
    public void IsStackable_ReturnsTrue()
    {
        var rule = new FirstResponderDiscountRule(0.05m);

        Assert.True(rule.IsStackable);
    }

    [Theory]
    [InlineData(ProductCategory.General)]
    [InlineData(ProductCategory.Christmas)]
    [InlineData(ProductCategory.Food)]
    public void FirstResponder_AppliesToAllCategories(ProductCategory category)
    {
        var rule = new FirstResponderDiscountRule(0.05m);
        var item = CartItem.CreateUnitPricedItem("Item", category, 10m, 1);
        var context = new CheckoutContext(new DateTime(2020, 6, 15), CustomerGroup.FirstResponder);

        Assert.True(rule.IsApplicable(item, context));
        Assert.Equal(0.05m, rule.GetDiscountRate(item, context));
    }

    [Fact]
    public void CombinedSeniorAndFirstResponder_Applies()
    {
        var rule = new FirstResponderDiscountRule(0.05m);
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(
            new DateTime(2020, 11, 30, 7, 11, 0),
            CustomerGroup.Senior | CustomerGroup.FirstResponder);

        Assert.True(rule.IsApplicable(item, context));
        Assert.Equal(0.05m, rule.GetDiscountRate(item, context));
    }

    [Fact]
    public void NonFirstResponder_DoesNotApply()
    {
        var rule = new FirstResponderDiscountRule(0.05m);
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30), CustomerGroup.Senior);

        Assert.False(rule.IsApplicable(item, context));
        Assert.Equal(0m, rule.GetDiscountRate(item, context));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void Constructor_InvalidRate_ThrowsArgumentOutOfRangeException(decimal rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new FirstResponderDiscountRule(rate));
    }

    [Fact]
    public void Methods_NullArguments_ThrowArgumentNullException()
    {
        var rule = new FirstResponderDiscountRule(0.05m);
        var item = CartItem.CreateUnitPricedItem("Item", ProductCategory.General, 10m, 1);
        var context = new CheckoutContext(new DateTime(2020, 6, 15), CustomerGroup.FirstResponder);

        Assert.Throws<ArgumentNullException>(() => rule.IsApplicable(null!, context));
        Assert.Throws<ArgumentNullException>(() => rule.IsApplicable(item, null!));
        Assert.Throws<ArgumentNullException>(() => rule.GetDiscountRate(null!, context));
        Assert.Throws<ArgumentNullException>(() => rule.GetDiscountRate(item, null!));
    }
}
