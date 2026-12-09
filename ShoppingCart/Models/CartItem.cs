    using ShoppingCart.Enums;
    using ShoppingCart.Interfaces;
    using ShoppingCart.Pricing;
    
    namespace ShoppingCart.Models;
    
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