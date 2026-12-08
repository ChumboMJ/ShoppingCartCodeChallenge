public readonly record struct AppliedDiscount(decimal Rate, bool IsStackable);

public interface IDiscountRule {
    bool IsStackable { get ; }
    bool IsApplicable(CartItem item, CheckoutContext context);
    decimal GetDiscountRate(CartItem item, CheckoutContext context);    
}