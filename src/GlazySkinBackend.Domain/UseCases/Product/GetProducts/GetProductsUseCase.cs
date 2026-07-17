using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Product;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Product.GetProducts;

internal class GetProductsUseCase:IRequestHandler<GetProductsQuery, IEnumerable<ProductDto>>
{
    private readonly IValidator<GetProductsQuery> _validator;
    private readonly IIntentionManager _intentionManager; 
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IGetProductsStorage _storage;

    public GetProductsUseCase(
        IValidator<GetProductsQuery> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage,
        IGetProductsStorage storage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _getCategoryStorage = getCategoryStorage;
        _storage = storage; 
    }
    
    
    public async Task<IEnumerable<ProductDto>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        _intentionManager.ThrowIfForbidden(ProductIntention.Get);

        var categoryExists = await _getCategoryStorage.CategoryExists(query.categoryId, cancellationToken);
        if (!categoryExists)
            throw new Exception("Category does not exists");

        return await _storage.GetProducts(query.categoryId, cancellationToken); 
    }
}