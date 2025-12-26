namespace GlazySkin.Domain.UseCases.Order.DeleteOreder;

public interface IDeleteOrderStorage
{
    Task DeleteOrder(Guid orderId); 
}