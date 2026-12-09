using ShoppingCart.Enums;
using ShoppingCart.Interfaces;
using ShoppingCart.Models;

namespace ShoppingCart.DiscountRules;

public sealed class SeasonalDiscountRule : IDiscountRule
{
    private readonly ProductCategory _targetCategory;
    private readonly IReadOnlyList<SeasonalDiscountTier> _tiers;

    public bool IsStackable => false;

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