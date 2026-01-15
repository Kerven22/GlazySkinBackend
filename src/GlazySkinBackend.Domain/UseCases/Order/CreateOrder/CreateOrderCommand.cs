namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

public record CreateOrderCommand(Guid UserId, Guid CategoryId, Guid ProductId, Guid CartId);