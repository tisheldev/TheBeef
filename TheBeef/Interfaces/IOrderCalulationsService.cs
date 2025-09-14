using TheBeef.Entities;

namespace TheBeef.Interfaces;

public interface IOrderCalulationsService
{
    public int CalculateSubtotal(List<IDish> dishes);
    public int ApplyDiscount(int subtotal, User user);
}