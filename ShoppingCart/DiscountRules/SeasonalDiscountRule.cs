public readonly struct MonthDay : IComparable<MonthDay>
{
    public int Month { get; }
    public int Day {get; }

    public MonthDay(int month, int day)
    {
        if (month < 1 || month > 12)
            throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");
        if (day < 1 || day > DateTime.DaysInMonth(2000, month)) // Year 2000 is a leap year
            throw new ArgumentOutOfRangeException(nameof(day), $"Day must be valid for month {month}.");

        Month = month;
        Day = day;
    }

    public int CompareTo(MonthDay other)
    {
        throw new NotImplementedException();
    }
}

public sealed class SeasonalDiscountTier
{
    public MonthDay Start { get; }
    public MonthDay End { get; }
    public decimal DiscountRate { get; }
    public SeasonalDiscountTier(MonthDay start, MonthDay end, decimal discountRate)
    {
        if (discountRate < 0m || discountRate > 1m)
            throw new ArgumentOutOfRangeException(nameof(discountRate), "Discount rate must be between 0 and 1.");
        Start = start;
        End = end;
        DiscountRate = discountRate;
    }
}

public sealed class SeasonalDiscountRule : IDiscountRule
{
    private readonly ProductCategory _targetCategory;
    private readonly IReadOnlyList<SeasonalDiscountTier> _tiers;

    public SeasonalDiscountRule(ProductCategory targetCategory, IEnumerable<SeasonalDiscountTier> tiers)
    {
        _targetCategory = targetCategory;
        _tiers = tiers?.ToList() ?? throw new ArgumentNullException(nameof(tiers));

        if (!_tiers.Any())
            throw new ArgumentException("At least one discount tier must be provided.", nameof(tiers));

        if (_tiers.Any(tier => tier == null))
            throw new ArgumentException("Discount tiers cannot contain null entries.", nameof(tiers));
    }

    public decimal GetDiscountRate(CartItem item, CheckoutContext context)
    {
        throw new NotImplementedException();
    }

    public bool IsApplicable(CartItem item, CheckoutContext context)
    {
        throw new NotImplementedException();
    }
}