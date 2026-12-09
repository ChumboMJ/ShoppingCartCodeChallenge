    using ShoppingCart.Interfaces;
    
    namespace ShoppingCart.Pricing;
    
    public sealed class WeightPricing : IPricingMeasure
    {
        public decimal Weight { get; }

        public WeightPricing(decimal weight)
        {
            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be a positive number.");
            Weight = weight;
        }

        public decimal CalculateSubtotal(decimal unitPrice) => unitPrice * Weight;
    }