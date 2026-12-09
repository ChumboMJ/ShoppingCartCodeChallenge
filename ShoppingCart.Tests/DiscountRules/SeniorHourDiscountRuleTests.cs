using ShoppingCart.DiscountRules;
using ShoppingCart.Enums;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.DiscountRules;

public class SeniorHourDiscountRuleTests
{
    private static SeniorHourDiscountRule CreateDefaultRule() =>
        new(ProductCategory.Food, TimeSpan.FromHours(7), TimeSpan.FromHours(9), 0.10m);

    [Theory]
    [InlineData(7, 0, 0)]
    [InlineData(7, 11, 0)]
    [InlineData(8, 59, 59)]
    public void Evaluate_SeniorWithinWindow_ReturnsNonStackableDiscount(int hour, int minute, int second)
    {
        var rule = CreateDefaultRule();
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30, hour, minute, second), CustomerGroup.Senior);

        Assert.Equal(new AppliedDiscount(0.10m, IsStackable: false), rule.Evaluate(item, context));
    }

    [Theory]
    [InlineData(6, 59, 59)]
    [InlineData(9, 0, 0)]
    public void Evaluate_SeniorOutsideWindow_ReturnsNull(int hour, int minute, int second)
    {
        var rule = CreateDefaultRule();
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30, hour, minute, second), CustomerGroup.Senior);

        Assert.Null(rule.Evaluate(item, context));
    }

    [Fact]
    public void Evaluate_NonSeniorDuringWindow_ReturnsNull()
    {
        var rule = CreateDefaultRule();
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30, 7, 11, 0), CustomerGroup.None);

        Assert.Null(rule.Evaluate(item, context));
    }

    [Fact]
    public void Evaluate_MultipleTargetCategories_AppliesToAllConfiguredCategories()
    {
        var rule = new SeniorHourDiscountRule(
            [ProductCategory.Food, ProductCategory.General],
            TimeSpan.FromHours(7),
            TimeSpan.FromHours(9),
            0.10m);
        var context = new CheckoutContext(new DateTime(2020, 11, 30, 8, 0, 0), CustomerGroup.Senior);

        var foodItem = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var generalItem = CartItem.CreateUnitPricedItem("Soap", ProductCategory.General, 3.99m, 1);
        var christmasItem = CartItem.CreateUnitPricedItem("Lights", ProductCategory.Christmas, 5.99m, 1);

        Assert.Equal(new AppliedDiscount(0.10m, IsStackable: false), rule.Evaluate(foodItem, context));
        Assert.Equal(new AppliedDiscount(0.10m, IsStackable: false), rule.Evaluate(generalItem, context));
        Assert.Null(rule.Evaluate(christmasItem, context));
    }

    [Fact]
    public void Constructor_InvalidArguments_ThrowExpectedExceptions()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new SeniorHourDiscountRule((IEnumerable<ProductCategory>)null!, TimeSpan.FromHours(7), TimeSpan.FromHours(9), 0.10m));
        Assert.Throws<ArgumentException>(() =>
            new SeniorHourDiscountRule(Array.Empty<ProductCategory>(), TimeSpan.FromHours(7), TimeSpan.FromHours(9), 0.10m));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SeniorHourDiscountRule((ProductCategory)99, TimeSpan.FromHours(7), TimeSpan.FromHours(9), 0.10m));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SeniorHourDiscountRule(ProductCategory.Food, TimeSpan.FromHours(-1), TimeSpan.FromHours(9), 0.10m));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SeniorHourDiscountRule(ProductCategory.Food, TimeSpan.FromHours(9), TimeSpan.FromHours(7), 0.10m));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SeniorHourDiscountRule(ProductCategory.Food, TimeSpan.FromHours(7), TimeSpan.FromHours(25), 0.10m));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SeniorHourDiscountRule(ProductCategory.Food, TimeSpan.FromHours(7), TimeSpan.FromHours(9), -0.05m));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new SeniorHourDiscountRule(ProductCategory.Food, TimeSpan.FromHours(7), TimeSpan.FromHours(9), 1.05m));
    }

    [Fact]
    public void Evaluate_NullArguments_ThrowArgumentNullException()
    {
        var rule = CreateDefaultRule();
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30, 7, 11, 0), CustomerGroup.Senior);

        Assert.Throws<ArgumentNullException>(() => rule.Evaluate(null!, context));
        Assert.Throws<ArgumentNullException>(() => rule.Evaluate(item, null!));
    }
}
