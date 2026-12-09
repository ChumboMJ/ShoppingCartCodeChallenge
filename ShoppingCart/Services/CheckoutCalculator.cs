using ShoppingCart.Interfaces;
using ShoppingCart.Models;

namespace ShoppingCart.Services;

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
            if (item == null)
                throw new ArgumentException("Cart cannot contain null items.", nameof(items));
            total += CalculateItemTotal(item, context);
        }

        return total;
    }

    private decimal CalculateItemTotal(CartItem item, CheckoutContext context)
    {
        var basePrice = item.CalculateSubtotal();
        
        var applicableDiscounts = _discountRules
            .Where(rule => rule.IsApplicable(item, context))
            .Select(rule => new AppliedDiscount(rule.GetDiscountRate(item, context), rule.IsStackable));

        return _discountPolicy.Apply(basePrice, applicableDiscounts);
    }
}