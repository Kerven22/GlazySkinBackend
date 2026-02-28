using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

public interface IGetOrdersUseCase
{
    Task<IEnumerable<OrderDto>> Execute(CancellationToken cancellationToken); //Common order
    Task<IEnumerable<OrderDto>> Execute(Guid userId, CancellationToken cancellationToken); //Get only one user's order
    Task<IEnumerable<OrderDto>> Execute(DateTimeOffset dateTimeOffset, CancellationToken cancellationToken); //Get orders only one day
    Task<IEnumerable<OrderDto>> Execute(DateTimeOffset start, DateTimeOffset end, CancellationToken cancellationToken); // Get oreders select dates
}