using GlazySkin.Domain.Models;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CategoryStorage;

internal class GetCategoriesesStorage:IGetCategoriesStorage
{
    private readonly GlazySkinDbContext _dbContext;

    public GetCategoriesesStorage(GlazySkinDbContext dbContext)
    {
        _dbContext = dbContext; 
    }
    public async Task<IEnumerable<CategoryDto>> GetAllCategories(CancellationToken cancellationToken)
    {
        var categories = await _dbContext.Categories
            .Select(c => new CategoryDto() { Id = c.CategoryId, Name = c.Name })
            .ToArrayAsync(cancellationToken);
        return categories; 
    }
}