using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

public interface IGetOrdersStorage
{
    Task<IEnumerable<OrderDto>> GetOrders(CancellationToken cancellationToken); 
}