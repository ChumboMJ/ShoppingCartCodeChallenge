    using ShoppingCart.Interfaces;
    
    namespace ShoppingCart.Pricing;
    
    public sealed class UnitPricing : IPricingMeasure
    {
        public int Quantity { get; }

         public UnitPricing(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be a positive number.");
            Quantity = quantity;
        }

        public decimal CalculateSubtotal(decimal unitPrice) => unitPrice * Quantity;
    }