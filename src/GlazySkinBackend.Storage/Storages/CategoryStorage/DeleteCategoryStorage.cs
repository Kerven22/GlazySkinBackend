using GlazySkin.Domain.UseCases.Category.DeleteCategory;
using GlazySkinBackend.Stroage.DbContexts;

namespace GlazySkinBackend.Stroage.Storages.CategoryStorage;

internal class DeleteCategoryStorage(
    GlazySkinDbContext _dbContext,
    IGetCategoryForDelete getCategoryForDelete):IDeleteCategoryStorage
{
    public async Task DeleteCategory(Guid categoryId, CancellationToken cancellationToken)
    {
        var category = await getCategoryForDelete.GetCategoryForDelete(categoryId, cancellationToken);
        _dbContext.Categories.Remove(category);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}