using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

internal class GetOrdersUseCase(IGetOrdersStorage _storage):IGetOrdersUseCase
{
    public async Task<IEnumerable<OrderDto>> Execute(CancellationToken cancellationToken)
    {
        return await _storage.GetOrders(cancellationToken); 
    }

    public async Task<IEnumerable<OrderDto>> Execute(Guid userId, CancellationToken cancellationToken)
    {
        return await _storage.GetOrderForUser(userId, cancellationToken); 
    }

    public async Task<IEnumerable<OrderDto>> Execute(DateTimeOffset dateTimeOffset, CancellationToken cancellationToken)
    {
        return await _storage.GetOrdersInDay(dateTimeOffset, cancellationToken);
    }

    public async Task<IEnumerable<OrderDto>> Execute(DateTimeOffset start, DateTimeOffset end, CancellationToken cancellationToken)
    {
        return await _storage.GetOrdersInInterval(start, end, cancellationToken);
    }
}