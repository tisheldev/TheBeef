namespace TheBeef.Interfaces;

public interface IObjectRepository<T>
{
    public T? GetById(string id);
    public IEnumerable<T> GetAll();
}