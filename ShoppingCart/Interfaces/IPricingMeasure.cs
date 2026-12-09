namespace ShoppingCart.Interfaces;

public interface IPricingMeasure
{
    decimal CalculateSubtotal(decimal unitPrice);
}