using ShoppingCart.Enums;
using ShoppingCart.Interfaces;
using ShoppingCart.Models;

namespace ShoppingCart.DiscountRules;

public sealed class SeniorHourDiscountRule : IDiscountRule
{
    private readonly HashSet<ProductCategory> _targetCategories;
    private readonly TimeSpan _startInclusive;
    private readonly TimeSpan _endExclusive;
    private readonly decimal _discountRate;
    private const CustomerGroup RequiredGroup = CustomerGroup.Senior;

    public SeniorHourDiscountRule(
        ProductCategory targetCategory,
        TimeSpan startInclusive,
        TimeSpan endExclusive,
        decimal discountRate)
        : this([targetCategory], startInclusive, endExclusive, discountRate)
    {
    }

    public SeniorHourDiscountRule(
        IEnumerable<ProductCategory> targetCategories,
        TimeSpan startInclusive,
        TimeSpan endExclusive,
        decimal discountRate)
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
    }

    public AppliedDiscount? Evaluate(CartItem item, CheckoutContext context)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        var time = context.CheckoutDate.TimeOfDay;

        var isApplicable = _targetCategories.Contains(item.ProductCategory)
            && context.HasGroup(RequiredGroup)
            && time >= _startInclusive
            && time < _endExclusive;

        return isApplicable
            ? new AppliedDiscount(_discountRate, IsStackable: false)
            : null;
    }
}