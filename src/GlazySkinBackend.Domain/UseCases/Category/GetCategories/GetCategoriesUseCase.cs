using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.GetCategories;

internal class GetCategoriesUseCase:IRequestHandler<GetCategoriesQuery, IEnumerable<CategoryDto>>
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
    public async Task<IEnumerable<CategoryDto>> Handle(GetCategoriesQuery query, CancellationToken cancellationToken)
    {
            _intentionManager.IsAllowed(CategoryIntention.Get);
            await Task.Delay(2000);
            return await _categoriesStorage.GetAllCategories(cancellationToken);
    }
}