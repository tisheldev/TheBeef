using TheBeef.Interfaces;

namespace TheBeef.Services;

public class ConsoleReceiptPrinter : IReceiptPrinter
{
    public void PrintReceipt(IOrderDetails orderDetails)
    {
        Console.WriteLine($"Receipt for {orderDetails.Costumer.Name}");
        Console.WriteLine("-------------------------");
        foreach (var dish in orderDetails.Dishes)
        {
            Console.WriteLine($"{dish.Name} - {dish.Price}");
        }
        Console.WriteLine("-------------------------");
        Console.WriteLine($"Subtotal: {orderDetails.Subtotal}");
        Console.WriteLine($"Total after discount: {orderDetails.Total}");
    }
}
