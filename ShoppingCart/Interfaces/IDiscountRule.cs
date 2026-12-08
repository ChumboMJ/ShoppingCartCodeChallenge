public interface IDiscountRule {
    bool IsApplicable(CartItem item, CheckoutContext context);
    decimal GetDiscountRate(CartItem item, CheckoutContext context);    
}