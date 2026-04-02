using AutoMapper;
using GlazySkin.Domain.UseCases.Category.UpdateCategoryPartially;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;  

namespace GlazySkinBackend.Stroage.Storages.CategoryStorage;

internal class UpdatePartiallyCategoryStorage(
    GlazySkinDbContext dbContext, 
    IMapper mapper):IUpdateCategoryPartiallyStorage
{
    public async Task<CategoryDto> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Categories.FindAsync(new object[] { id }, cancellationToken);

        // МАППИНГ: Переносим изменения из DTO в Entity
        return mapper.Map<CategoryDto>(entity);
    }

    public async Task<CategoryDto> UpdateAndSave(CategoryDto dto, CancellationToken cancellationToken)
    {
        // Находим сущность, которую EF уже "знает" (она в кэше после первого запроса)
        var entity = await dbContext.Categories.FindAsync(new object[] { dto.Id }, cancellationToken);

        // МАППИНГ: Переносим изменения из DTO в Entity
        mapper.Map(dto, entity); 

        // СОХРАНЕНИЕ: EF видит изменения в полях entity и сделает UPDATE только для них
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<CategoryDto>(entity);
    }
}