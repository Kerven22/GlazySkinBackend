using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

public interface IGetCategoriesStorage
{
    Task<IEnumerable<CategoryDto>> GetAllCategories(CancellationToken cancellationToken); 
}