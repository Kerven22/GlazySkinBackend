using FluentValidation;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Product.GetProduct;

public class GetProductUseCase:IGetProductUseCase
{
    private readonly IValidator<GetProductQuery> _validator;
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IGetProductStorage _getProductStorage; 

    public GetProductUseCase(
        IValidator<GetProductQuery> validator,
        IGetCategoryStorage getCategoryStorage, 
        IGetProductStorage getProductStorage)
    {
        _validator = validator;
        _getCategoryStorage = getCategoryStorage;
        _getProductStorage = getProductStorage;
    }
    
    public async Task<ProductDto> Execute(GetProductQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);
        
        var categoryExists = await _getCategoryStorage.CategoryExists(query.categoryId, cancellationToken);
        if (!categoryExists)
            throw new CategoryNotFoundException(query.categoryId);
        
        var productDto = await _getProductStorage.GetProduct(query.categoryId, query.productId, cancellationToken);
        if (productDto is null)
            throw new ProductNotFoundException(query.productId);
        
        return productDto;
    }
}