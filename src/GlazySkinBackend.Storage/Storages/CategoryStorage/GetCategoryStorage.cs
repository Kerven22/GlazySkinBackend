using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CategoryStorage;

internal class GetCategoryStorage:IGetCategoryStorage, IGetCategoryForDelete
{
    private readonly GlazySkinDbContext _dbContext;

    public GetCategoryStorage(GlazySkinDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public Task<CategoryDto> GetCategory(Guid Id, CancellationToken cancellationToken)
    {
        var categoryDto = _dbContext.Categories
            .Where(c=>Id.Equals(c.CategoryId))
            .Select((c => new CategoryDto() { Id = c.CategoryId, Name = c.Name }))
            .FirstOrDefaultAsync(cancellationToken);
        return categoryDto; 
    }
    

    public async Task<bool> CategoryExists(Guid categoryId, CancellationToken cancellationToken)
    {
        return await _dbContext.Categories.AnyAsync(c => categoryId.Equals(c.CategoryId), cancellationToken); 
    }

    public async Task<Category> GetCategoryForDelete(Guid Id, CancellationToken cancellationToken)
    {
        return await _dbContext.Categories.FirstAsync(c => c.CategoryId == Id, cancellationToken);
    }
}