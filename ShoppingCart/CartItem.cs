    public enum ProductCategory
    {
        General,
        Christmas,
        Food
    }

    public interface IPricingMeasure
    {
        decimal CalculateSubtotal(decimal unitPrice);
    }
    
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

    public sealed class CartItem
    {
        public string ProductName { get; set; }
        public ProductCategory ProductCategory { get; set; }
        public decimal UnitPrice { get; set; }
        public IPricingMeasure Measure { get; set; }

        public CartItem(string productName, ProductCategory productCategory, decimal unitPrice, IPricingMeasure measure)
        {
            if(string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name is required.", nameof(productName));
            if(unitPrice < 0m)  
                throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");

            ProductName = productName;
            ProductCategory = productCategory;
            UnitPrice = unitPrice;
            Measure = measure ?? throw new ArgumentNullException(nameof(measure), "Pricing measure is required.");
        }

        public decimal CalculateSubtotal() => Measure.CalculateSubtotal(UnitPrice);

        public static CartItem CreateUnitPricedItem(string productName, ProductCategory productCategory, decimal unitPrice, int quantity) =>
            new CartItem(productName, productCategory, unitPrice, new UnitPricing(quantity));

        public static CartItem CreateWeightPricedItem(string productName, ProductCategory productCategory, decimal unitPrice, decimal weight) =>
            new CartItem(productName, productCategory, unitPrice, new WeightPricing(weight));
    }