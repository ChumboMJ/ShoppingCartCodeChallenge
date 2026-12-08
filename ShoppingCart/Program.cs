class Program
{
    static void Main(string[] args)
    {
        var calculator = CreateCheckoutCalculator();

        Console.WriteLine("Hello, World!");
    }

    static ICheckoutCalculator CreateCheckoutCalculator()
    {
        var christmasTiers = new[]
        {
            new SeasonalDiscountTier(new MonthDay(Month.December, 1),  new MonthDay(Month.December, 14), 0.20m),
            new SeasonalDiscountTier(new MonthDay(Month.December, 15), new MonthDay(Month.December, 25), 0.60m),
            new SeasonalDiscountTier(new MonthDay(Month.December, 26), new MonthDay(Month.December, 31), 0.90m)
        };

        var discountRules = new IDiscountRule[]
        {
            new SeasonalDiscountRule(ProductCategory.Christmas, christmasTiers),
            new SeniorHourDiscountRule(TimeSpan.FromHours(7), new TimeSpan(8, 59, 59), 0.10m)
        };
        
        IDiscountPolicy discountPolicy = new BestDiscountWinsPolicy();
        return new CheckoutCalculator(discountPolicy, discountRules);
    }
}