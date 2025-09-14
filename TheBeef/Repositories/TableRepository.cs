using TheBeef.Entities;
using TheBeef.Interfaces;
namespace TheBeef.Repositories;

public class TableRepository:JsonRepository<Table>
{
    public TableRepository(string filePath) : base(filePath){}
    
}