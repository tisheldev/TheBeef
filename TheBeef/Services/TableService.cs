using TheBeef.Interfaces;
using TheBeef.Repositories;

namespace TheBeef.Services;

public class TableService : ITableService
{
    private readonly TableRepository _tableRepository;
    
    public TableService(TableRepository tableRepository) 
    {
        _tableRepository = tableRepository;
    }

    public string? FindTable(int seats)
    {
         return (from table in _tableRepository.GetAll() where table.Seats >= seats && table.Status == false select table.Id).FirstOrDefault();
    }
}