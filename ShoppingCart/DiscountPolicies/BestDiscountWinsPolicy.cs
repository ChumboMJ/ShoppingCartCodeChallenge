public class BestDiscountWinsPolicy : IDiscountPolicy
{
    public decimal Apply(decimal basePrice, IEnumerable<decimal> discountRates)
    {
        var rates = discountRates.ToList();
        if (rates.Count == 0)
        {
            return basePrice;
        }

        var bestRate = Math.Clamp(rates.Max(), 0m, 1m);
        return basePrice * (1m - bestRate);
    }
}