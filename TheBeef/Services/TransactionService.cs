using TheBeef.Entities;
using TheBeef.Interfaces;
using TheBeef.Repositories;

namespace TheBeef.Services;

public class TransactionService : ITransactionService
{
    private UserRepository _userRepository;
    
    public TransactionService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public bool Withdraw(int amount, User user)
    {
        if (user.Wallet < amount)
            return false;
        user.Wallet -= amount;
        _userRepository.Update(user);
        return true;
    }
    
    public void Deposit(int amount, User user)
    {
        user.Wallet += amount;
        _userRepository.Update(user);
    }
}