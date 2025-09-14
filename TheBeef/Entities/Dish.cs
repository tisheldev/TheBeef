using TheBeef.Interfaces;

namespace TheBeef.Entities;

public class    Dish : IDish
{
    public string Id { get; }
    public string Name { get; }
    public int Price { get; }

    public Dish(string name, int price)
    {
        Id = Guid.NewGuid().ToString();
        Name = name;
        Price = price;
    }
}