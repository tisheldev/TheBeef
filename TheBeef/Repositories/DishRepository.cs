using TheBeef.Entities;
using TheBeef.Interfaces;
namespace TheBeef.Repositories;

public class DishRepository:JsonRepository<Dish>, IDishRepository
{
    public DishRepository(string filePath) : base(filePath){}
    
    public Dish? GetByName(string name)
    {
        return GetAll().FirstOrDefault(o => o.Name == name);
    }
}  