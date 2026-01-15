using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategories;

internal class GetCategoriesUseCase:IGetCategoriesUseCase
{
    private readonly IIntentionManager _intentionManager; 
    private readonly IGetCategoriesStorage _categoriesStorage;
    private readonly DomainMetrics _metrics;
    public GetCategoriesUseCase(
        IIntentionManager intentionManager,
        IGetCategoriesStorage categoriesStorage,
        DomainMetrics metrics)
    {
        _intentionManager = intentionManager; 
        _categoriesStorage = categoriesStorage;
        _metrics = metrics; 
    }
    public async Task<IEnumerable<CategoryDto>> Execute(CancellationToken cancellationToken)
    {
        try
        {
            _intentionManager.IsAllowed(CategoryIntention.Get); 
            var resutl = await _categoriesStorage.GetAllCategories(cancellationToken);
            _metrics.CategoriesFetch(true);
            return resutl;
        }
        catch (Exception e)
        {
            _metrics.CategoriesFetch(false);
            throw;
        }

    }
}