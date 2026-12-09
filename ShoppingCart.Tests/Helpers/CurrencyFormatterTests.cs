using ShoppingCart.Helpers;

namespace ShoppingCart.Tests.Helpers;

public class CurrencyFormatterTests
{
    [Theory]
    [InlineData(0, "$0.00")]
    [InlineData(10.7489, "$10.75")]
    [InlineData(10.745, "$10.75")]
    [InlineData(348.90, "$348.90")]
    [InlineData(34.8900, "$34.89")]
    [InlineData(74.5483, "$74.55")]
    [InlineData(67.09347, "$67.09")]
    [InlineData(1234.5, "$1,234.50")]
    public void ToUsd_RoundsHalfUpAndFormatsUsCurrency(decimal amount, string expected)
    {
        Assert.Equal(expected, amount.ToUsd());
    }
}
