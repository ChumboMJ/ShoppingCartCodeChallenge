using ShoppingCart.Models;

namespace ShoppingCart.Interfaces;

public interface IDiscountRule {
    bool IsStackable { get ; }
    bool IsApplicable(CartItem item, CheckoutContext context);
    decimal GetDiscountRate(CartItem item, CheckoutContext context);    
}