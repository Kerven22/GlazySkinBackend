using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Product;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.ProductUseCases.Models;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.CreateProduct;

public class CreateProductUseCase:ICreateProductUseCase
{
    private readonly IValidator<CreateProductCommand> _validator;
    private readonly IIntentionManager _intentionManager; 
    private readonly ICreateProductStorage _createProductStorage;
    private readonly IGetCategoryStorage _getCategoryExist;

    public CreateProductUseCase(
        IValidator<CreateProductCommand> validator, 
        IIntentionManager intentionManager,
        ICreateProductStorage createProductStorage,
        IGetCategoryStorage getCategoryExist)
    {
        _validator = validator;
        _intentionManager = intentionManager;
        _createProductStorage = createProductStorage;
        _getCategoryExist = getCategoryExist;
    }
    
    public async Task<ProductDto> Execute(CreateProductCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAsync(command, cancellationToken);

        _intentionManager.ThrowIfForbidden(ProductIntention.Create);

        var categoryExist = await _getCategoryExist.CategoryExists(command.CategoryId, cancellationToken);
        if (!categoryExist)
            throw new CategoryNotFoundException(command.CategoryId);

        var productDto = await _createProductStorage.CreateProduct(command.CategoryId, command.Name, command.price, cancellationToken);

        return productDto;
    }
}