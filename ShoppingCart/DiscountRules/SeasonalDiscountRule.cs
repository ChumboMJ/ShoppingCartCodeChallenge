public sealed class SeasonalDiscountTier
{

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