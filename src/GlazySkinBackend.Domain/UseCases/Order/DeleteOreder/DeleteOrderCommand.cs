namespace GlazySkin.Domain.UseCases.Order.DeleteOreder;

public record DeleteOrderCommand(Guid OrderId, Guid UserId); 