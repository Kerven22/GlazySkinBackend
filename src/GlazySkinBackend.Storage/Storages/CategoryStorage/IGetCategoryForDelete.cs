using GlazySkinBackend.Stroage.Entities.Models;

namespace GlazySkinBackend.Stroage.Storages.CategoryStorage;

internal interface IGetCategoryForDelete
{
    Task<Category> GetCategoryForDelete(Guid categoryId, CancellationToken cancellationToken);
}