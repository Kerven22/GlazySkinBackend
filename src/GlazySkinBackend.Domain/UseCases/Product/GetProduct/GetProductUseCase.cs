using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Product;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Exceptions;
using MediatR;

namespace GlazySkin.Domain.UseCases.Product.GetProduct;

public class GetProductUseCase:IRequestHandler<GetProductQuery,ProductDto>
{
    private readonly IValidator<GetProductQuery> _validator;
    private readonly IIntentionManager _intentionManager; 
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IGetProductStorage _getProductStorage; 

    public GetProductUseCase(
        IValidator<GetProductQuery> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage, 
        IGetProductStorage getProductStorage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _getCategoryStorage = getCategoryStorage;
        _getProductStorage = getProductStorage;
    }
    
    public async Task<ProductDto> Handle(GetProductQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        _intentionManager.ThrowIfForbidden(ProductIntention.Get);
        
        var categoryExists = await _getCategoryStorage.CategoryExists(query.categoryId, cancellationToken);
        if (!categoryExists)
            throw new CategoryNotFoundException(query.categoryId);
        
        var productDto = await _getProductStorage.GetProduct(query.categoryId, query.productId, cancellationToken);
        if (productDto is null)
            throw new ProductNotFoundException(query.productId);
        
        return productDto;
    }
}