using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

public interface IUpdateCategoryUseCase
{
    Task<CategoryDto> Execute(UpdateCategoryCommand updateCategoryCommand, CancellationToken cancellationToken); 
}