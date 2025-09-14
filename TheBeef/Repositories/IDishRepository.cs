using TheBeef.Entities;
using TheBeef.Interfaces;

namespace TheBeef.Repositories;

public interface IDishRepository
{
    Dish? GetByName(string name);
    Dish? GetById(string id);
    IEnumerable<Dish> GetAll();
    void Add(Dish obj);
    void Update(Dish obj);
    void Delete(string id);
}