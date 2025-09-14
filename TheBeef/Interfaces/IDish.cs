namespace TheBeef.Interfaces;

public interface IDish : IBeefObject
{
    string Name { get; }
    int Price { get;  }
}