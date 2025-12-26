using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Order.CreateOrder;

namespace GlazySkinBackend.Storage.Storages.OrderStorage;

internal class CreateOrderStorage:ICreateOrderStorage
{
    public Task<OrderDto> CreateOrder(Guid userId, Guid categoryId, Guid productId, Guid cartId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}