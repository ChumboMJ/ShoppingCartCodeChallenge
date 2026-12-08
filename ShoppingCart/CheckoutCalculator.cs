public sealed class CheckoutCalculator : ICheckoutCalculator
{
    private readonly IReadOnlyList<IDiscountRule> _discountRules;
    private readonly IDiscountPolicy _discountPolicy;

    public CheckoutCalculator(IDiscountPolicy discountPolicy, IEnumerable<IDiscountRule> discountRules)
    {
        if (discountRules == null)
            throw new ArgumentNullException(nameof(discountRules));

        _discountRules = discountRules.ToList();

        if (_discountRules.Any(rule => rule == null))
            throw new ArgumentException("Discount rules cannot contain null entries.", nameof(discountRules));

        _discountPolicy = discountPolicy
            ?? throw new ArgumentNullException(nameof(discountPolicy));
    }

    public decimal Calculate(IEnumerable<CartItem> items, CheckoutContext context)
    {
        if (items == null)
            throw new ArgumentNullException(nameof(items));
        if (context == null)
            throw new ArgumentNullException(nameof(context));

        decimal total = 0m;

        foreach (var item in items)
        {
            decimal basePrice = item.GetBasePrice();
            var applicableDiscountRates = new List<decimal>();

            foreach (var rule in _discountRules)
            {
                if (rule.IsApplicable(item, context))
                {
                    applicableDiscountRates.Add(rule.GetDiscountedRate(item, context));
                }
            }

            decimal finalPrice = _discountPolicy.Apply(basePrice, applicableDiscountRates);
            totalPrice += finalPrice;
        }

        return totalPrice;
    }
}