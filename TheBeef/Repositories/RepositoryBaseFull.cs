using TheBeef.Interfaces;

namespace TheBeef.Repositories;

public abstract class RepositoryBaseFull<T> : IObjectRepository<T> where T : IBeefObject
{
    private List<T>? _objects;
    public abstract T? GetById(string id);
    public abstract IEnumerable<T> GetAll();
    public abstract void Add(T obj);
    public abstract void Update(T obj);
    public abstract void Delete(string id);
}