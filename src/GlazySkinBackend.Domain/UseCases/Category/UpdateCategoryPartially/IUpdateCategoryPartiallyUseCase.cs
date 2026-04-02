using GlazySkinBackend.Domain.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategoryPartially;

public interface IUpdateCategoryPartiallyUseCase
{
    Task<CategoryDto> Execute(Guid categoryId, JsonPatchDocument<CategoryDto> categoryDto, CancellationToken cancellationToken); 
}