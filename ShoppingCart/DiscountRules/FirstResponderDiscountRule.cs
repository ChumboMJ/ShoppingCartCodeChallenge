    using ShoppingCart.Enums;
    using ShoppingCart.Interfaces;
    using ShoppingCart.Models;
    
    namespace ShoppingCart.DiscountRules;
    
    public sealed class FirstResponderDiscountRule : IDiscountRule
    {
        private const CustomerGroup RequiredGroup = CustomerGroup.FirstResponder;
        
        private readonly decimal _discountRate;

        public bool IsStackable => true;

        public FirstResponderDiscountRule(decimal discountRate)
        {
            if (discountRate < 0m || discountRate > 1m)
                throw new ArgumentOutOfRangeException(nameof(discountRate), "Discount rate must be between 0 and 1.");
       
            _discountRate = discountRate;       
        }

        public bool IsApplicable(CartItem item, CheckoutContext context)
        {
            ArgumentNullException.ThrowIfNull(item);
            ArgumentNullException.ThrowIfNull(context);
            
            return context.HasGroup(RequiredGroup);
        }

        public decimal GetDiscountRate(CartItem item, CheckoutContext context) => IsApplicable(item, context) ? _discountRate : 0m;
    }