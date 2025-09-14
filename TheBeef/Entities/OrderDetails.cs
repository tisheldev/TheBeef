using TheBeef.Interfaces;

namespace TheBeef.Entities;

public class OrderDetails : IOrderDetails
{
    public List<IDish> Dishes { get; }
    public User Costumer { get; }
    public int Subtotal { get; }
    public int Total { get; }
    
    public OrderDetails(List<IDish> dishes, User costumer, int subtotal, int total)
    {
        Dishes = dishes;
        Costumer = costumer;
        Subtotal = subtotal;
        Total = total;
    }
}