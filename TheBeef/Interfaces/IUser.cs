using TheBeef.Entities;

namespace TheBeef.Interfaces;

public interface IUser  : IBeefObject
{
    string Name { get; }
    int Wallet { get; set; }
    MembershipType Membership { get; }
       
}