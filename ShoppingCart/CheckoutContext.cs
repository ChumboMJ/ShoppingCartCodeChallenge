[Flags]
public enum CustomerGroup
{
    None = 0,
    Senior = 1,
    FirstResponder = 2
}

public sealed class CheckoutContext
{
    public DateTime CheckoutDate { get; }
    public CustomerGroup CustomerGroups { get; }
    public CheckoutContext(DateTime checkoutDate, CustomerGroup customerGroups = CustomerGroup.None)
    {
        CheckoutDate = checkoutDate;
        CustomerGroups = customerGroups;
    }
    public bool HasGroup(CustomerGroup group) => (CustomerGroups & group) == group;
}