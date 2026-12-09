using ShoppingCart.Enums;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.Models;

public class MonthDayTests
{
    [Theory]
    [InlineData(Month.January, 1)]
    [InlineData(Month.February, 29)]
    [InlineData(Month.April, 30)]
    [InlineData(Month.December, 31)]
    public void Constructor_ValidDates_SetsProperties(Month month, int day)
    {
        var monthDay = new MonthDay(month, day);

        Assert.Equal(month, monthDay.Month);
        Assert.Equal(day, monthDay.Day);
    }

    [Theory]
    [InlineData((Month)0, 1)]
    [InlineData((Month)13, 1)]
    public void Constructor_InvalidMonth_ThrowsArgumentOutOfRangeException(Month month, int day)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MonthDay(month, day));
    }

    [Theory]
    [InlineData(Month.January, 0)]
    [InlineData(Month.January, 32)]
    [InlineData(Month.February, 30)]
    [InlineData(Month.April, 31)]
    public void Constructor_InvalidDayForMonth_ThrowsArgumentOutOfRangeException(Month month, int day)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MonthDay(month, day));
    }

    [Fact]
    public void FromDateTime_ExtractsMonthAndDay()
    {
        var monthDay = MonthDay.FromDateTime(new DateTime(2020, 12, 25, 15, 30, 0));

        Assert.Equal(Month.December, monthDay.Month);
        Assert.Equal(25, monthDay.Day);
    }

    [Fact]
    public void CompareTo_OrdersByMonthThenDay()
    {
        var nov30 = new MonthDay(Month.November, 30);
        var dec1 = new MonthDay(Month.December, 1);
        var dec15 = new MonthDay(Month.December, 15);
        var dec15Copy = new MonthDay(Month.December, 15);

        Assert.True(nov30.CompareTo(dec1) < 0);
        Assert.True(dec1.CompareTo(nov30) > 0);
        Assert.True(dec1.CompareTo(dec15) < 0);
        Assert.True(dec15.CompareTo(dec1) > 0);
        Assert.Equal(0, dec15.CompareTo(dec15Copy));
    }

    [Fact]
    public void ToString_FormatsMonthNameAndDay()
    {
        var monthDay = new MonthDay(Month.December, 25);

        Assert.Equal("December 25", monthDay.ToString());
    }
}
