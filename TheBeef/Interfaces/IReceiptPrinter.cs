using TheBeef.Interfaces;

namespace TheBeef.Interfaces;

public interface IReceiptPrinter
{
    void PrintReceipt(IOrderDetails orderDetails);
}
