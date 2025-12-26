using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.CreateCategory;

public interface ICreateCategoryUseCase
{
    Task<CategoryDto> Execute(CreateCategoryCommand categoryCommand, CancellationToken cancellationToken); 
}