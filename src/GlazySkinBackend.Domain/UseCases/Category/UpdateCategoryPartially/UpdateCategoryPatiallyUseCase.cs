using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategoryPartially;

internal class UpdateCategoryPatiallyUseCase(
    IUpdateCategoryPartiallyStorage updateCategoryPartiallyStorage):IUpdateCategoryPartiallyUseCase
{
// UseCase
    public async Task<CategoryDto> Execute(Guid id, JsonPatchDocument<CategoryDto> patch, CancellationToken ct)
    {
        // 1. Получаем DTO из Storage
        var dto = await updateCategoryPartiallyStorage.GetById(id, ct); 
        if (dto == null) throw new Exception("Not Found");

        // 2. ПРИМЕНЯЕМ ЛОГИКУ ПАТЧА (только к DTO)
        patch.ApplyTo(dto);

        // 3. Возвращаем измененный DTO в Storage для маппинга в Entity и сохранения
        return await updateCategoryPartiallyStorage.UpdateAndSave(dto, ct);
    }

}