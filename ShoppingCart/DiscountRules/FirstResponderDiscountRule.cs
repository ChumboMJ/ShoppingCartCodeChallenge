    public sealed class FirstResponderDiscountRule : IDiscountRule
    {
        private const CustomerGroup RequiredGroup = CustomerGroup.FirstResponder;
        
        private readonly decimal _discountRate;

        public FirstResponderDiscountRule(decimal discountRate)
        {
            if (discountRate < 0m || discountRate > 1m)
                throw new ArgumentOutOfRangeException(nameof(discountRate), "Discount rate must be between 0 and 1.");
       
            _discountRate = discountRate;       
        }

        public bool IsApplicable(CartItem item, CheckoutContext context)
        {
            throw new NotImplementedException();
        }

        public decimal GetDiscountRate(CartItem item, CheckoutContext context)
        {
            throw new NotImplementedException();
        }

    }