using ShoppingCart.Enums;
using ShoppingCart.Interfaces;
using ShoppingCart.Models;

namespace ShoppingCart.DiscountRules;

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

    public AppliedDiscount? Evaluate(CartItem item, CheckoutContext context)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);

        if (item.ProductCategory != _targetCategory)
            return null;

        var matchingTier = _tiers.FirstOrDefault(tier => tier.Contains(context.CheckoutDate));
        return matchingTier is null
            ? null
            : new AppliedDiscount(matchingTier.DiscountRate, IsStackable: false);
    }
}