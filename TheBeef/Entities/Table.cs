using TheBeef.Interfaces;

namespace TheBeef.Entities;

public class Table : ITable
{
    public string Id { get; }
    public int Seats { get; }
    public bool Status { get; }

    public Table(int seats, bool status)
    {
        Id = Guid.NewGuid().ToString();
        Seats = seats;
        Status = status;
    }
}