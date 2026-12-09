using ShoppingCart.DiscountRules;
using ShoppingCart.Enums;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.DiscountRules;

public class SeniorHourDiscountRuleTests
{
    private static SeniorHourDiscountRule CreateDefaultRule() =>
        new(ProductCategory.Food, TimeSpan.FromHours(7), TimeSpan.FromHours(9), 0.10m);

    [Fact]
    public void IsStackable_ReturnsFalse()
    {
        Assert.False(CreateDefaultRule().IsStackable);
    }

    [Theory]
    [InlineData(6, 59, 59, false, 0.00)]
    [InlineData(7, 0, 0, true, 0.10)]
    [InlineData(7, 11, 0, true, 0.10)]
    [InlineData(8, 59, 59, true, 0.10)]
    [InlineData(9, 0, 0, false, 0.00)]
    public void SeniorDuringWindow_AppliesHalfOpenTimeBounds(
        int hour, int minute, int second, bool expectedApplicable, decimal expectedRate)
    {
        var rule = CreateDefaultRule();
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30, hour, minute, second), CustomerGroup.Senior);

        Assert.Equal(expectedApplicable, rule.IsApplicable(item, context));
        Assert.Equal(expectedRate, rule.GetDiscountRate(item, context));
    }

    [Fact]
    public void NonSeniorDuringWindow_DoesNotApply()
    {
        var rule = CreateDefaultRule();
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30, 7, 11, 0), CustomerGroup.None);

        Assert.False(rule.IsApplicable(item, context));
        Assert.Equal(0m, rule.GetDiscountRate(item, context));
    }

    [Fact]
    public void MultipleTargetCategories_AppliesToAllConfiguredCategories()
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

        Assert.True(rule.IsApplicable(foodItem, context));
        Assert.True(rule.IsApplicable(generalItem, context));
        Assert.False(rule.IsApplicable(christmasItem, context));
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
    public void Methods_NullArguments_ThrowArgumentNullException()
    {
        var rule = CreateDefaultRule();
        var item = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 11, 30, 7, 11, 0), CustomerGroup.Senior);

        Assert.Throws<ArgumentNullException>(() => rule.IsApplicable(null!, context));
        Assert.Throws<ArgumentNullException>(() => rule.IsApplicable(item, null!));
        Assert.Throws<ArgumentNullException>(() => rule.GetDiscountRate(null!, context));
        Assert.Throws<ArgumentNullException>(() => rule.GetDiscountRate(item, null!));
    }
}
