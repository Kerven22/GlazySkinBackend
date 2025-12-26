namespace GlazySkin.Domain.UseCases.Order.UpdateOrder;

public record UpdateOrderCommand(Guid OrderId, Guid UserId, Guid CategoryId, Guid ProductId);