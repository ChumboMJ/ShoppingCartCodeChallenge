using ShoppingCart.Enums;
using ShoppingCart.Models;

namespace ShoppingCart.Tests.Models;

public class CheckoutContextTests
{
    [Fact]
    public void Constructor_DefaultsToNoCustomerGroups()
    {
        var date = new DateTime(2020, 11, 30);
        var context = new CheckoutContext(date);

        Assert.Equal(date, context.CheckoutDate);
        Assert.Equal(CustomerGroup.None, context.CustomerGroups);
        Assert.False(context.HasGroup(CustomerGroup.Senior));
        Assert.False(context.HasGroup(CustomerGroup.FirstResponder));
    }

    [Fact]
    public void HasGroup_CombinedFlags_MatchesEachIndividualAndCombinedGroup()
    {
        var context = new CheckoutContext(
            new DateTime(2020, 12, 17),
            CustomerGroup.Senior | CustomerGroup.FirstResponder);

        Assert.True(context.HasGroup(CustomerGroup.Senior));
        Assert.True(context.HasGroup(CustomerGroup.FirstResponder));
        Assert.True(context.HasGroup(CustomerGroup.Senior | CustomerGroup.FirstResponder));
    }
}
