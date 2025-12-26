using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

public interface IUpdateCategoryStorage
{
    Task<CategoryDto> UpdateCategory(Guid categoryId, string title, CancellationToken cancellationToken); 
}