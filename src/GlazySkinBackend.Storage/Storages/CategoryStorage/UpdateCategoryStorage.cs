using AutoMapper;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Category.UpdateCategory;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CategoryStorage;

internal class UpdateCategoryStorage(
    GlazySkinDbContext _dbContext,
    IMapper _mapper):IUpdateCategoryStorage
{
    public async Task<CategoryDto> UpdateCategory(Guid categoryId, string title, CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories
            .FirstAsync(c => c.CategoryId == categoryId, cancellationToken);

        category.Name = title;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CategoryDto>(category);
    }
}