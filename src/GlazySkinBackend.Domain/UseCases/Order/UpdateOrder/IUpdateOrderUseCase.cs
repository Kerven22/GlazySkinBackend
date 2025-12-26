using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.UpdateOrder;

public interface IUpdateOrderUseCase
{
    Task<OrderDto> Execute(UpdateOrderCommand command,CancellationToken cancellationToken);
}