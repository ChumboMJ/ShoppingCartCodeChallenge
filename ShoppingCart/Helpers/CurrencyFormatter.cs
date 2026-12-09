using System.Globalization;

namespace ShoppingCart.Helpers;

public static class CurrencyFormatter
{
    private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    public static string ToUsd(this decimal amount)
    {
        var rounded = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        return rounded.ToString("C2", UsCulture);
    }
}