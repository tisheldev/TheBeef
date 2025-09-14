using TheBeef.Entities;

namespace TheBeef.Interfaces;

public interface ITransactionService
{
    bool Withdraw(int amount, User user);
    void Deposit(int amount, User user);
}