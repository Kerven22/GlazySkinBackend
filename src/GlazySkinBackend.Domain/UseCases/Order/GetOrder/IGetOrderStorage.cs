using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order;

public interface IGetOrderStorage
{
    Task<OrderDto> GetOrder(Guid orderId, CancellationToken cancellationToken);
}