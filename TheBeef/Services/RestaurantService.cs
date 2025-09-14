using TheBeef.Entities;
using TheBeef.Interfaces;
using TheBeef.Repositories;

namespace TheBeef.Services;

public class RestaurantService
{
    private readonly ITableService _tableService;
    private readonly ITransactionService _transactionService;
    private readonly IReceiptService _receiptService;
    private readonly IDishRepository _dishRepository;

    public RestaurantService(ITableService tableService,ITransactionService transactionService, IReceiptService receiptService, IDishRepository dishRepository)
    {
        _tableService = tableService;
        _transactionService = transactionService;
        _receiptService = receiptService;
        _dishRepository = dishRepository;
    }
    
    public bool ProcessSeating(List<User> costumers)
    {
        var seats = costumers.Count;
        var tableId = _tableService.FindTable(seats);
        return tableId != null;
    }

    public IOrderDetails ProcessOrder(List<string> dishNames, User user)
    {
        List<IDish> dishes = new List<IDish>();
        foreach (var dishName in dishNames)
        {
            var dish = _dishRepository.GetByName(dishName);
            if (dish == null)
            {
                throw new Exception("Dish not found");
            }
            dishes.Add(dish);
        }
        
        return _receiptService.CreateRecipt(dishes, user);
    }

    public bool ProcessPayment(IOrderDetails orderDetails)
    {
        return _transactionService.Withdraw(orderDetails.Total, orderDetails.Costumer);
    }
    
    public void PrintReceipt(IOrderDetails orderDetails)
    {
        _receiptService.PrintReceipt(orderDetails);
    }
}