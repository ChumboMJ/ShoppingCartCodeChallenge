public sealed class SeniorHourDiscountRule : IDiscountRule
{
    private readonly HashSet<ProductCategory> _targetCategories;
    private readonly TimeSpan _startInclusive;
    private readonly TimeSpan _endExclusive;
    private readonly decimal _discountRate;
    private readonly CustomerGroup _requiredGroup;

    public SeniorHourDiscountRule(
        ProductCategory targetCategory,
        TimeSpan startInclusive,
        TimeSpan endExclusive,
        decimal discountRate,
        CustomerGroup requiredGroup = CustomerGroup.Senior)
        : this([targetCategory], startInclusive, endExclusive, discountRate, requiredGroup)
    {
    }

    public SeniorHourDiscountRule(
        IEnumerable<ProductCategory> targetCategories,
        TimeSpan startInclusive,
        TimeSpan endExclusive,
        decimal discountRate,
        CustomerGroup requiredGroup = CustomerGroup.Senior)
    {
        ArgumentNullException.ThrowIfNull(targetCategories);

        _targetCategories = new HashSet<ProductCategory>(targetCategories);

        if (_targetCategories.Count == 0)
            throw new ArgumentException("At least one product category must be provided.", nameof(targetCategories));

        if (_targetCategories.Any(category => !Enum.IsDefined(category)))
            throw new ArgumentOutOfRangeException(nameof(targetCategories), "Target categories contain an invalid product category.");

        if (startInclusive < TimeSpan.Zero || startInclusive >= TimeSpan.FromDays(1))
            throw new ArgumentOutOfRangeException(nameof(startInclusive), "Start time must be within a 24-hour day.");

        if (endExclusive <= startInclusive || endExclusive > TimeSpan.FromDays(1))
            throw new ArgumentOutOfRangeException(nameof(endExclusive), "End time must be after start time and within a 24-hour day.");

        if (discountRate < 0m || discountRate > 1m)
            throw new ArgumentOutOfRangeException(nameof(discountRate), "Discount rate must be between 0 and 1.");

        _startInclusive = startInclusive;
        _endExclusive = endExclusive;
        _discountRate = discountRate;
        _requiredGroup = requiredGroup;
    }

    public bool IsApplicable(CartItem item, CheckoutContext context)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        var time = context.CheckoutDate.TimeOfDay;
        
        return _targetCategories.Contains(item.ProductCategory)
            && context.HasGroup(_requiredGroup)
            && time >= _startInclusive
            && time < _endExclusive;
    }

    public decimal GetDiscountRate(CartItem item, CheckoutContext context) => IsApplicable(item, context) ? _discountRate : 0m;
}