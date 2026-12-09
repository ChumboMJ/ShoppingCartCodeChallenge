using ShoppingCart.DiscountRules;
using ShoppingCart.Enums;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.DiscountRules;

public class SeasonalDiscountRuleTests
{
    private static SeasonalDiscountRule CreateChristmasRule(bool extendIntoJanuary = false)
    {
        var clearanceEnd = extendIntoJanuary
            ? new MonthDay(Month.January, 31)
            : new MonthDay(Month.December, 31);

        return new SeasonalDiscountRule(
            ProductCategory.Christmas,
            [
                new SeasonalDiscountTier(new MonthDay(Month.December, 1), new MonthDay(Month.December, 14), 0.20m),
                new SeasonalDiscountTier(new MonthDay(Month.December, 15), new MonthDay(Month.December, 25), 0.60m),
                new SeasonalDiscountTier(new MonthDay(Month.December, 26), clearanceEnd, 0.90m)
            ]);
    }

    [Theory]
    [InlineData(2020, 12, 1, 0.20)]
    [InlineData(2020, 12, 14, 0.20)]
    [InlineData(2020, 12, 15, 0.60)]
    [InlineData(2020, 12, 25, 0.60)]
    [InlineData(2020, 12, 26, 0.90)]
    [InlineData(2020, 12, 31, 0.90)]
    public void Evaluate_WithinChristmasTiers_ReturnsExpectedNonStackableDiscount(
        int year, int month, int day, decimal expectedRate)
    {
        var rule = CreateChristmasRule();
        var item = CartItem.CreateUnitPricedItem("Tree", ProductCategory.Christmas, 169m, 1);
        var context = new CheckoutContext(new DateTime(year, month, day));

        var result = rule.Evaluate(item, context);

        Assert.Equal(new AppliedDiscount(expectedRate, IsStackable: false), result);
    }

    [Theory]
    [InlineData(2020, 11, 30)]
    [InlineData(2021, 1, 1)]
    public void Evaluate_OutsideChristmasTiers_ReturnsNull(int year, int month, int day)
    {
        var rule = CreateChristmasRule();
        var item = CartItem.CreateUnitPricedItem("Tree", ProductCategory.Christmas, 169m, 1);
        var context = new CheckoutContext(new DateTime(year, month, day));

        Assert.Null(rule.Evaluate(item, context));
    }

    [Theory]
    [InlineData(2020, 12, 30, 0.90)]
    [InlineData(2021, 1, 15, 0.90)]
    public void Evaluate_ExtendedToJanuary_AppliesClearanceRateAcrossNewYear(
        int year, int month, int day, decimal expectedRate)
    {
        var rule = CreateChristmasRule(extendIntoJanuary: true);
        var item = CartItem.CreateUnitPricedItem("Ornaments", ProductCategory.Christmas, 8m, 5);
        var context = new CheckoutContext(new DateTime(year, month, day));

        Assert.Equal(new AppliedDiscount(expectedRate, IsStackable: false), rule.Evaluate(item, context));
    }

    [Fact]
    public void Evaluate_ExtendedToJanuary_AfterJanuaryReturnsNull()
    {
        var rule = CreateChristmasRule(extendIntoJanuary: true);
        var item = CartItem.CreateUnitPricedItem("Ornaments", ProductCategory.Christmas, 8m, 5);
        var context = new CheckoutContext(new DateTime(2021, 2, 1));

        Assert.Null(rule.Evaluate(item, context));
    }

    [Fact]
    public void Evaluate_NonTargetCategory_ReturnsNull()
    {
        var rule = CreateChristmasRule();
        var foodItem = CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1);
        var context = new CheckoutContext(new DateTime(2020, 12, 20));

        Assert.Null(rule.Evaluate(foodItem, context));
    }

    [Fact]
    public void Constructor_InvalidArguments_ThrowExpectedExceptions()
    {
        var validTier = new SeasonalDiscountTier(new MonthDay(Month.December, 1), new MonthDay(Month.December, 31), 0.20m);

        Assert.Throws<ArgumentOutOfRangeException>(() => new SeasonalDiscountRule((ProductCategory)99, [validTier]));
        Assert.Throws<ArgumentNullException>(() => new SeasonalDiscountRule(ProductCategory.Christmas, null!));
        Assert.Throws<ArgumentException>(() => new SeasonalDiscountRule(ProductCategory.Christmas, []));
        Assert.Throws<ArgumentException>(() => new SeasonalDiscountRule(ProductCategory.Christmas, [validTier, null!]));
    }

    [Fact]
    public void Evaluate_NullArguments_ThrowArgumentNullException()
    {
        var rule = CreateChristmasRule();
        var item = CartItem.CreateUnitPricedItem("Tree", ProductCategory.Christmas, 169m, 1);
        var context = new CheckoutContext(new DateTime(2020, 12, 20));

        Assert.Throws<ArgumentNullException>(() => rule.Evaluate(null!, context));
        Assert.Throws<ArgumentNullException>(() => rule.Evaluate(item, null!));
    }
}
