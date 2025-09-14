using TheBeef.Interfaces;
using Newtonsoft.Json;

namespace TheBeef.Repositories;

public class ApiRepository<T> : RepositoryBaseReadonly<T> where T : IBeefObject
{
    private readonly HttpClient _httpClient;
    
    public ApiRepository(string url)
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(url) };
    }
    
    public override T? GetById(string id)
    {
        throw new NotImplementedException();
    }

    public override IEnumerable<T> GetAll()
    {
        throw new NotImplementedException();
    }

    public T? GetByName(string name)
    {
        
    }
}