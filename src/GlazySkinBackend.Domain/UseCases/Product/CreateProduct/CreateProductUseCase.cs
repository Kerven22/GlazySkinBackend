using FluentValidation;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.ProductUseCases.Models;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.CreateProduct;

public class CreateProductUseCase:ICreateProductUseCase
{
    private readonly ICreateProductStorage _createProductStorage;
    private readonly IValidator<CreateProductCommand> _validator;
    private readonly IGetCategoryStorage _getCategoryExist;

    public CreateProductUseCase(
        ICreateProductStorage createProductStorage,
        IValidator<CreateProductCommand> validator, 
        IGetCategoryStorage getCategoryExist)
    {
        _createProductStorage = createProductStorage;
        _validator = validator;
        _getCategoryExist = getCategoryExist;
    }
    
    public async Task<ProductDto> Execute(CreateProductCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAsync(command, cancellationToken);

        var categoryExist = await _getCategoryExist.CategoryExists(command.CategoryId, cancellationToken);
        if (!categoryExist)
            throw new CategoryNotFoundException(command.CategoryId);

        var productDto = await _createProductStorage.CreateProduct(command.CategoryId, command.Name, command.price, cancellationToken);

        return productDto;
    }
}