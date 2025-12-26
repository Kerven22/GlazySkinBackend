using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

public interface ICreateOrderUseCase
{
    Task<OrderDto> Execute(CreateOrderCommand command, CancellationToken cancellationToken); 
}