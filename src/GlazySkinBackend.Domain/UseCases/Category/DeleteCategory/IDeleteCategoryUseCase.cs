namespace GlazySkin.Domain.UseCases.Category.DeleteCategory;

public interface IDeleteCategoryUseCase
{
    Task Execute(DeleteCategoryCommand command, CancellationToken cancellationToken);
}