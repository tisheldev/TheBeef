using TheBeef.Entities;
using TheBeef.Interfaces;

namespace TheBeef.Services;

public class ReceiptService : IReceiptService
{
    private readonly IOrderCalulationsService _orderCalculationsService;
    private readonly IReceiptPrinter _receiptPrinter;

    public ReceiptService(IOrderCalulationsService orderCalculationsService, IReceiptPrinter receiptPrinter)
    {
        _orderCalculationsService = orderCalculationsService;
        _receiptPrinter = receiptPrinter;
    }
        
    public IOrderDetails CreateRecipt(List<IDish> dishes, User costumer)
    {
        var subtotal = _orderCalculationsService.CalculateSubtotal(dishes);
        var total = _orderCalculationsService.ApplyDiscount(subtotal, costumer);
        return new OrderDetails(dishes, costumer, subtotal, total);
        
    }
    
    public void PrintReceipt(IOrderDetails orderDetails)
    {
        _receiptPrinter.PrintReceipt(orderDetails);
    }
    
}