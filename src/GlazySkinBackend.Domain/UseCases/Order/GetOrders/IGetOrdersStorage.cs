using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

public interface IGetOrdersStorage
{
    Task<IEnumerable<OrderDto>> GetOrders(CancellationToken cancellationToken);
    Task<IEnumerable<OrderDto>> GetOrderForUser(Guid userId, CancellationToken cancellationToken);

    Task<IEnumerable<OrderDto>> GetOrdersByDate(DateTimeOffset dateTimeOffset, CancellationToken cancellationToken);

    Task<IEnumerable<OrderDto>> GetOrdersInInterval(DateTimeOffset start, DateTimeOffset end,
        CancellationToken cancellationToken); 
}