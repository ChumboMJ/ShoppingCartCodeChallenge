using ShoppingCart.Models;

namespace ShoppingCart.Interfaces;

public interface IDiscountRule
{
    AppliedDiscount? Evaluate(CartItem item, CheckoutContext context);
}