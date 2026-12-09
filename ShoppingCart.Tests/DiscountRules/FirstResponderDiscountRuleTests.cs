using ShoppingCart.DiscountRules;
using ShoppingCart.Enums;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.DiscountRules;

public class FirstResponderDiscountRuleTests
{
    [Theory]
    [InlineData(ProductCategory.General)]
    [InlineData(ProductCategory.Christmas)]
    [InlineData(ProductCategory.Food)]
    public void Evaluate_FirstResponder_ReturnsStackableDiscountForAllCategories(ProductCategory category)
    {
        var rule = new FirstResponderDiscountRule(0.05m);
        var item = CartItem.CreateUnitPricedItem("Item", category, 10m, 1);
        var context = new CheckoutContext(new DateTime(2020, 6, 15), CustomerGroup.FirstResponder);

        Assert.Equal(new AppliedDiscount(0.05m, IsStackable: true), rule.Evaluate(item, context));
    }

    [Fact]
    public void Evaluate_CombinedSeniorAndFirstResponder_ReturnsStackableDiscount()
    {
        var rule = new FirstResponderDiscountRule(0.05m);
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(
            new DateTime(2020, 11, 30, 7, 11, 0),
            CustomerGroup.Senior | CustomerGroup.FirstResponder);

        Assert.Equal(new AppliedDiscount(0.05m, IsStackable: true), rule.Evaluate(item, context));
    }

    [Fact]
    public void Evaluate_NonFirstResponder_ReturnsNull()
    {
        var rule = new FirstResponderDiscountRule(0.05m);
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30), CustomerGroup.Senior);

        Assert.Null(rule.Evaluate(item, context));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void Constructor_InvalidRate_ThrowsArgumentOutOfRangeException(decimal rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new FirstResponderDiscountRule(rate));
    }

    [Fact]
    public void Evaluate_NullArguments_ThrowArgumentNullException()
    {
        var rule = new FirstResponderDiscountRule(0.05m);
        var item = CartItem.CreateUnitPricedItem("Item", ProductCategory.General, 10m, 1);
        var context = new CheckoutContext(new DateTime(2020, 6, 15), CustomerGroup.FirstResponder);

        Assert.Throws<ArgumentNullException>(() => rule.Evaluate(null!, context));
        Assert.Throws<ArgumentNullException>(() => rule.Evaluate(item, null!));
    }
}
