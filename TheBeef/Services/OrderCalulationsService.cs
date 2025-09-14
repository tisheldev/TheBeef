using TheBeef.Entities;
using TheBeef.Interfaces;

namespace TheBeef.Services;

public class OrderCalulationsService:IOrderCalulationsService
{
    public int CalculateSubtotal(List<IDish> dishes)
    {
        return dishes.Sum(d => d.Price);
    }
    
    public int ApplyDiscount(int totalPrice, User user)
    {
        if (user.Membership == MembershipType.Premium)
            return (int)(totalPrice * 0.9);
        return totalPrice;
    }
}