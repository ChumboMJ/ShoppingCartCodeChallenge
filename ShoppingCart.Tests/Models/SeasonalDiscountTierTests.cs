using ShoppingCart.Enums;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.Models;

public class SeasonalDiscountTierTests
{
    [Theory]
    [InlineData(2020, 12, 1, true)]
    [InlineData(2020, 12, 7, true)]
    [InlineData(2020, 12, 14, true)]
    [InlineData(2020, 11, 30, false)]
    [InlineData(2020, 12, 15, false)]
    public void Contains_NormalRange_EvaluatesInclusively(int year, int month, int day, bool expected)
    {
        var tier = new SeasonalDiscountTier(
            new MonthDay(Month.December, 1),
            new MonthDay(Month.December, 14),
            0.20m);

        Assert.Equal(expected, tier.Contains(new DateTime(year, month, day)));
    }

    [Theory]
    [InlineData(2020, 12, 25, false)]
    [InlineData(2020, 12, 26, true)]
    [InlineData(2020, 12, 31, true)]
    [InlineData(2021, 1, 1, true)]
    [InlineData(2021, 1, 15, true)]
    [InlineData(2021, 1, 31, true)]
    [InlineData(2021, 2, 1, false)]
    public void Contains_YearWrappingRange_HandlesDecToJan(int year, int month, int day, bool expected)
    {
        var tier = new SeasonalDiscountTier(
            new MonthDay(Month.December, 26),
            new MonthDay(Month.January, 31),
            0.90m);

        Assert.Equal(expected, tier.Contains(new DateTime(year, month, day)));
    }

    [Fact]
    public void Contains_SingleDayRange_MatchesOnlyThatDay()
    {
        var tier = new SeasonalDiscountTier(
            new MonthDay(Month.December, 25),
            new MonthDay(Month.December, 25),
            0.50m);

        Assert.True(tier.Contains(new DateTime(2020, 12, 25)));
        Assert.False(tier.Contains(new DateTime(2020, 12, 24)));
        Assert.False(tier.Contains(new DateTime(2020, 12, 26)));
    }

    [Fact]
    public void Constructor_UninitializedStartOrEnd_ThrowsArgumentException()
    {
        var validDate = new MonthDay(Month.December, 1);

        Assert.Throws<ArgumentException>(() => new SeasonalDiscountTier(default, validDate, 0.20m));
        Assert.Throws<ArgumentException>(() => new SeasonalDiscountTier(validDate, default, 0.20m));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void Constructor_InvalidDiscountRate_ThrowsArgumentOutOfRangeException(decimal rate)
    {
        var start = new MonthDay(Month.December, 1);
        var end = new MonthDay(Month.December, 14);

        Assert.Throws<ArgumentOutOfRangeException>(() => new SeasonalDiscountTier(start, end, rate));
    }
}
