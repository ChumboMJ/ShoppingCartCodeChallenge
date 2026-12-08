public interface IDiscountPolicy
{
    decimal Apply(decimal basePrice, IEnumerable<AppliedDiscount> discounts);
}