namespace TheBeef.Interfaces;

public interface ITable :  IBeefObject
{
    int Seats { get; }
    bool Status { get; }
}