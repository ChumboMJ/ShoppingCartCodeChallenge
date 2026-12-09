using ShoppingCart.Models;
using ShoppingCart.Interfaces;

namespace ShoppingCart.DiscountPolicies;

public sealed class BestPlusStackableDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal basePrice, IEnumerable<AppliedDiscount> discounts)
    {
        var list = discounts.ToList();

        if (list.Count == 0)
            return basePrice;
        
        var bestNonStackable = list
            .Where(d => !d.IsStackable)
            .Select(d => d.Rate)
            .DefaultIfEmpty(0m)
            .Max();
        
        var stackableTotal = list
            .Where(d => d.IsStackable)
            .Sum(d => d.Rate);
        
        var finalRate = Math.Clamp(bestNonStackable + stackableTotal, 0m, 1m);
        
        return basePrice * (1m - finalRate);
    }
}