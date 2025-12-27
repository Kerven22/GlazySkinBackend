using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategories;

internal class GetCategoriesUseCase:IGetCategoriesUseCase
{
    private readonly IIntentionManager _intentionManager; 
    private readonly IGetCategoriesStorage _categoriesStorage; 
    public GetCategoriesUseCase(
        IIntentionManager intentionManager,
        IGetCategoriesStorage categoriesStorage)
    {
        _intentionManager = intentionManager; 
        _categoriesStorage = categoriesStorage; 
    }
    public async Task<IEnumerable<CategoryDto>> Execute(CancellationToken cancellationToken)
    {
        _intentionManager.IsAllowed(CategoryIntention.Get);
        
        return await _categoriesStorage.GetAllCategories(cancellationToken);
    }
}