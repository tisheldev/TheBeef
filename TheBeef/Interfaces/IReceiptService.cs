using TheBeef.Entities;

namespace TheBeef.Interfaces;

public interface IReceiptService
{
    IOrderDetails CreateRecipt(List<IDish> dishes, User costumer);
    void PrintReceipt(IOrderDetails orderDetails);
}