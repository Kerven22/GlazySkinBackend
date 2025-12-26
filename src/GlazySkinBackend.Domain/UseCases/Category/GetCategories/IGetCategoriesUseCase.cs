using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategories;

public interface IGetCategoriesUseCase
{
    Task<IEnumerable<CategoryDto>> Execute(CancellationToken cancellationToken); 
}