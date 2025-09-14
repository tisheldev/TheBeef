using TheBeef.Entities;
using TheBeef.Repositories;
using TheBeef.Interfaces;

namespace TheBeef.Services;

public class UserService
{
    private UserRepository _userRepository;
    
    public UserService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    
    public bool RegisterUser(string name)
    {
        if (_userRepository.GetByName(name)!=null)
            return false;
        User user = new User(name);
        _userRepository.Add(user);
        return true;
    }
    
    public User? LoginUser(string name)
    {
         return _userRepository.GetByName(name);
    }
}