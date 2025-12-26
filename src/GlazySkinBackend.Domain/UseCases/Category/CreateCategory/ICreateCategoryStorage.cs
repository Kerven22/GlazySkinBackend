using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.CreateCategory;

public interface ICreateCategoryStorage
{
    Task<CategoryDto> CreateCategory(string name, CancellationToken cancellationToken); 
}