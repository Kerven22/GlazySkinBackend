using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

public interface IUpdateCategoryUseCase
{
    Task<CategoryDto> Execute(CategoryUpdateCommand categoryCommand, CancellationToken cancellationToken); 
}