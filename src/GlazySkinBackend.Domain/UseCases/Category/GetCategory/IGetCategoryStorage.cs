using GlazySkin.Domain.Models;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

public interface IGetCategoryStorage
{
    Task<CategoryDto> GetGategory(Guid Id, CancellationToken cancellationToken);
    Task<bool> CategoryExists(Guid categoryId, CancellationToken cancellationToken); 
}