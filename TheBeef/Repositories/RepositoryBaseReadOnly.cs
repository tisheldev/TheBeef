using TheBeef.Interfaces;

namespace TheBeef.Repositories;

public abstract class RepositoryBaseReadonly<T> : IObjectRepository<T> where T : IBeefObject
{
    private List<T>? _objects;
    public abstract T? GetById(string id);
    public abstract IEnumerable<T> GetAll();
}