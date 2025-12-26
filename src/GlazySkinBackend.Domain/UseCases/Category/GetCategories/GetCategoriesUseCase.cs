using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Category.GetCategories;

internal class GetCategoriesUseCase:IGetCategoriesUseCase
{
    private readonly IGetCategoriesStorage _categoriesStorage; 
    public GetCategoriesUseCase(IGetCategoriesStorage categoriesStorage)
    {
        _categoriesStorage = categoriesStorage; 
    }
    public async Task<IEnumerable<CategoryDto>> Execute(CancellationToken cancellationToken)
    {
        var categories = await _categoriesStorage.GetAllCategories(cancellationToken);
        return categories; 
    }
}