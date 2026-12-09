using ShoppingCart.Models;

namespace ShoppingCart.Interfaces;

public interface ICheckoutCalculator
{
    decimal Calculate(IEnumerable<CartItem> items, CheckoutContext context);
}