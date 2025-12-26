using FluentValidation;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.UpdateProduc;

internal class UpdateProductUseCase:IUpdateProductUseCase
{
    private readonly IValidator<UpdateProductCommand> _validator;
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IUpdateProductStorage _storage; 
    
    public async Task<ProductDto> Execute(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        var categoryExists = await _getCategoryStorage.CategoryExists(command.CategoryId, cancellationToken);
        if (!categoryExists)
            throw new Exception("Category does not exists!");
        
        return await _storage.UpdateProduct(command.CategoryId, command.ProductId, command.Name, command.Price,
            cancellationToken);
    }
}