using GlazySkin.Domain.Models;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategory;

public interface IGetCategoryUseCase
{
    Task<CategoryDto> Execute(GetCategoryCommand command, CancellationToken cancellationToken); 
}