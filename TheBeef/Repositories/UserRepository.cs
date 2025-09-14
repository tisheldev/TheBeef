using TheBeef.Entities;
using TheBeef.Interfaces;

namespace TheBeef.Repositories;

public class UserRepository : JsonRepository<User>
{
    public UserRepository(string filePath) : base(filePath){}
    
    public User? GetByName(string name)
    {
        return GetAll().FirstOrDefault(o => o.Name == name);
    }

}