using GlazySkin.Domain.Models;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.UpdateOrder;

public interface IUpdateOrderStorage
{
    Task<OrderDto> UpdateOrder(Guid orderId, Guid userId, Guid categoryId, Guid ProductId, CancellationToken cancellationToken);
}