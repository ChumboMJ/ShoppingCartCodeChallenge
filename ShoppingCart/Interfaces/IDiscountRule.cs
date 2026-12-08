public interface IDiscountRule {
    bool IsApplicable(CartItem item, CheckoutContext context);
    decimal GetDiscountedRate(CartItem item, CheckoutContext context);    
}