using TheBeef.Entities;

namespace TheBeef.Interfaces;

public interface IOrderDetails
{
    List<IDish> Dishes { get; }
    User Costumer { get; }
    int Subtotal { get; }
    int Total { get; }
    
}