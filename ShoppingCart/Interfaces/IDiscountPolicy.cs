public interface IDiscountPolicy
{
    decimal Apply(decimal basePrice, IEnumerable<decimal> discountRates);
}