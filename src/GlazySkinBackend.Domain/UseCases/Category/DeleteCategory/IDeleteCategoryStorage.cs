namespace GlazySkin.Domain.UseCases.Category.DeleteCategory;

public interface IDeleteCategoryStorage
{
    Task DeleteCategory(Guid categoryId, CancellationToken cancellationToken); 
}