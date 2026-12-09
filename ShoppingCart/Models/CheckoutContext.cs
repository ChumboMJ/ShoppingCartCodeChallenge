using ShoppingCart.Enums;

namespace ShoppingCart.Models;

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