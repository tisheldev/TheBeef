using TheBeef.Interfaces;

namespace TheBeef.Entities;

public class User : IUser
{
    public string Id { get; }
    public string Name { get; }
    public int Wallet { get; set; }
    public MembershipType Membership { get; set; }

    public User(string name, int wallet=20, MembershipType membership=MembershipType.Regular)
    {
        Id = Guid.NewGuid().ToString();
        Name = name;
        Wallet = wallet;
        Membership = membership;
    }
}