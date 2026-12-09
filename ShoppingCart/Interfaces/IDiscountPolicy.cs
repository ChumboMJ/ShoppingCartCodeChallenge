using ShoppingCart.Models;

namespace ShoppingCart.Interfaces;

public interface IDiscountPolicy
{
    decimal Apply(decimal basePrice, IEnumerable<AppliedDiscount> discounts);
}