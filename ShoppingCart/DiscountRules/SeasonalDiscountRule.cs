public enum Month
{
    January = 1, February, March, April, May, June, July, August, September, October, November, December
}

public readonly struct MonthDay : IComparable<MonthDay>
{
    public Month Month { get; }
    public int Day { get; }

    public MonthDay(Month month, int day)
    {
        if (!Enum.IsDefined(month))
            throw new ArgumentOutOfRangeException(nameof(month), "Invalid month.");

        if (day < 1 || day > DateTime.DaysInMonth(2024, (int)month)) //2024 is a leap year
            throw new ArgumentOutOfRangeException(nameof(day), $"Invalid day {day} for {month}.");

        Month = month;
        Day = day;
    }

    public int CompareTo(MonthDay other)
    {
        var monthCompare = ((int)Month).CompareTo((int)other.Month);
        return monthCompare != 0 ? monthCompare : Day.CompareTo(other.Day);
    }

    public static MonthDay FromDateTime(DateTime date) => new MonthDay((Month)date.Month, date.Day);

    public override string ToString() => $"{Month} {Day}";
}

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

public sealed class SeasonalDiscountRule : IDiscountRule
{
    private readonly ProductCategory _targetCategory;
    private readonly IReadOnlyList<SeasonalDiscountTier> _tiers;

    public SeasonalDiscountRule(ProductCategory targetCategory, IEnumerable<SeasonalDiscountTier> tiers)
    {
        if (!Enum.IsDefined(targetCategory))
            throw new ArgumentOutOfRangeException(nameof(targetCategory), "Invalid product category.");

        ArgumentNullException.ThrowIfNull(tiers);

        _targetCategory = targetCategory;
        _tiers = tiers.ToList();

        if (!_tiers.Any())
            throw new ArgumentException("At least one discount tier must be provided.", nameof(tiers));

        if (_tiers.Any(tier => tier == null))
            throw new ArgumentException("Discount tiers cannot contain null entries.", nameof(tiers));
    }

    public bool IsApplicable(CartItem item, CheckoutContext context)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        
        return item.ProductCategory == _targetCategory
            && FindMatchingTier(context.CheckoutDate) != null;
    }

    public decimal GetDiscountRate(CartItem item, CheckoutContext context)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        if (item.ProductCategory != _targetCategory)
            return 0m;
        
        return FindMatchingTier(context.CheckoutDate)?.DiscountRate ?? 0m;
    }

    private SeasonalDiscountTier? FindMatchingTier(DateTime date) => _tiers.FirstOrDefault(tier => tier.Contains(date));
}