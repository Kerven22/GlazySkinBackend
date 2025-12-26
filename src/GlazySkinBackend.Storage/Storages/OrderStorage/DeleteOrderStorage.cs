using GlazySkin.Domain.UseCases.Order.DeleteOreder;
using GlazySkinBackend.Stroage.DbContexts;

namespace GlazySkinBackend.Storage.Storages.OrderStorage;

internal class DeleteOrderStorage:IDeleteOrderStorage
{
    private readonly GlazySkinDbContext _dbContext;
    
    public DeleteOrderStorage(
        GlazySkinDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task DeleteOrder(Guid orderId)
    {
        var order = _dbContext.Orders.First(o=>o.OrederId==orderId);
        _dbContext.Orders.Remove(order);
        await _dbContext.SaveChangesAsync();
    }
}