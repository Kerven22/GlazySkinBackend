using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order;

public interface IGetOrderUseCase
{
    Task<OrderDto> Execute(GetOrderQuery query, CancellationToken cancellationToken); 
}