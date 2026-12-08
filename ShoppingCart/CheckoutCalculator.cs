public sealed class CheckoutCalculator : ICheckoutCalculator
{
    private readonly IDiscountPolicy _discountPolicy;
    private readonly IEnumerable<IDiscountRule> _discountRules;

    public CheckoutCalculator(IDiscountPolicy discountPolicy, IEnumerable<IDiscountRule> discountRules)
    {
        _discountPolicy = discountPolicy;
        _discountRules = discountRules;
    }

    public decimal Calculate(IEnumerable<CartItem> items, CheckoutContext context)
    {
        decimal totalPrice = 0m;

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