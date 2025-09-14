using TheBeef.Interfaces;
using Newtonsoft.Json;

namespace TheBeef.Repositories;

public class JsonRepository<T> : RepositoryBaseFull<T> where T : IBeefObject
{
    private readonly string _filePath;
    private List<T> _items;
    
    public JsonRepository(string filePath)
    {
        _filePath = filePath;
        _items = LoadItems() ?? new List<T>();
    }

    public override IEnumerable<T> GetAll()
    {
        return _items;
    }
    
    public override T? GetById(string id)
    {
        return _items.FirstOrDefault(o => o.Id == id);
    }

    public override void Add(T obj)
    {
        if (_items.Any(i => i.Id == obj.Id))
            throw new InvalidOperationException($"Item with ID {obj.Id} already exists.");
            
        _items.Add(obj);
        SaveItems();
    }

    public override void Update(T obj)
    {
        var index = _items.FindIndex(i => i.Id == obj.Id);
        if (index == -1)
            throw new KeyNotFoundException($"Item with ID {obj.Id} not found.");
            
        _items[index] = obj;
        SaveItems();
    }

    public override void Delete(string id)
    {
        var item = GetById(id);
        if (item == null)
            throw new KeyNotFoundException($"Item with ID {id} not found.");
            
        _items.Remove(item);
        SaveItems();
    }
    
    private List<T>? LoadItems()
    {
        var json = File.ReadAllText(_filePath);
        var settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto,
            Formatting = Formatting.Indented
        };
        return JsonConvert.DeserializeObject<List<T>>(json, settings) ?? new List<T>();
    }
    
    private void SaveItems()
    {
        var settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto,
            Formatting = Formatting.Indented
        };
        var json = JsonConvert.SerializeObject(_items, settings);
        File.WriteAllText(_filePath, json);
    }
}