using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategoryPartially;

public interface IUpdateCategoryPartiallyStorage
{
    Task<CategoryDto> GetById(Guid id, CancellationToken cancellationToken);
    Task<CategoryDto> UpdateAndSave(CategoryDto dto, CancellationToken cancellationToken); 
}