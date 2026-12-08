public interface ICheckoutCalculator
{
    decimal Calculate(IEnumerable<CartItem> items, CheckoutContext context);
}