public sealed class SeniorHourDiscountRule : IDiscountRule
{
    private readonly TimeSpan _startTime;
    private readonly TimeSpan _endTime;
    private readonly decimal _discountRate;

    public SeniorHourDiscountRule(TimeSpan startTime, TimeSpan endTime, decimal discountRate)
    {
        _startTime = startTime;
        _endTime = endTime;
        _discountRate = discountRate;
    }

    public bool IsApplicable(CartItem item, CheckoutContext context)
    {
        return context.HasGroup(CustomerGroup.Senior) &&
               context.CheckoutDate.TimeOfDay >= _startTime &&
               context.CheckoutDate.TimeOfDay <= _endTime;
    }

    public decimal GetDiscountedRate(CartItem item, CheckoutContext context)
    {
        return _discountRate;
    }
}