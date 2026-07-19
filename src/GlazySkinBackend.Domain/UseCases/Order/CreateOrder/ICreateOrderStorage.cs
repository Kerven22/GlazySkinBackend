using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

public interface ICreateOrderStorage
{
    Task<OrderDto> CreateOrder(Guid userId, List<CreateOrderItemCommand> prodcutsIds, CancellationToken cancellationToken);
}