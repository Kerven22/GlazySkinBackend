using GlazySkin.Domain.UseCases.Category.DeleteCategory;

namespace GlazySkin.Domain.UseCases.Order.DeleteOreder;

public interface IDeleteOrderUseCase
{
    Task<bool> Execute(DeleteOrderCommand command, CancellationToken cancellationToken); 
}