namespace ShoppingCart.Models;

public sealed class SeasonalDiscountTier
{
    public MonthDay Start { get; }
    public MonthDay End { get; }
    public decimal DiscountRate { get; }

    public SeasonalDiscountTier(MonthDay start, MonthDay end, decimal discountRate)
    {
        if (start.Day == 0)
            throw new ArgumentException("Start date must be initialized.", nameof(start));
        if (end.Day == 0)
            throw new ArgumentException("End date must be initialized.", nameof(end));
        if (discountRate < 0m || discountRate > 1m)
            throw new ArgumentOutOfRangeException(nameof(discountRate), "Discount rate must be between 0 and 1.");

        Start = start;
        End = end;
        DiscountRate = discountRate;
    }

    public bool Contains(DateTime date)
    {
        var current = MonthDay.FromDateTime(date);
        // Normal range (e.g., Dec 1 – Dec 14) vs. year-wrapping range (e.g., Dec 26 – Jan 31)
        return Start.CompareTo(End) <= 0
            ? current.CompareTo(Start) >= 0 && current.CompareTo(End) <= 0
            : current.CompareTo(Start) >= 0 || current.CompareTo(End) <= 0;
    }
}