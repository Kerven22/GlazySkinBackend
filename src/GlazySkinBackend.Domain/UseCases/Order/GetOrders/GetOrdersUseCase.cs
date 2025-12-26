using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

public class GetOrdersUseCase(IGetOrdersStorage _storage):IGetOrdersUseCase
{
    public async Task<IEnumerable<OrderDto>> Execute(CancellationToken cancellationToken)
    {
        return await _storage.GetOrders(cancellationToken); 
    }

    public Task<IEnumerable<OrderDto>> Execute(Guid userId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<OrderDto>> Execute(DateTimeOffset dateTimeOffset, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<OrderDto>> Execute(DateTimeOffset start, DateTimeOffset end, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}