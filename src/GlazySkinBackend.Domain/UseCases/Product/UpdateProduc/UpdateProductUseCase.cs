using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Product;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Product.UpdateProduc;

internal class UpdateProductUseCase:IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IValidator<UpdateProductCommand> _validator;
    private readonly IIntentionManager _intentionManager;
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IUpdateProductStorage _storage;

    public UpdateProductUseCase(
        IValidator<UpdateProductCommand> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage,
        IUpdateProductStorage storage)
    {
        _validator = validator;
        _intentionManager = intentionManager;
        _getCategoryStorage = getCategoryStorage;
        _storage = storage; 
    }
    
    public async Task<ProductDto> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        _intentionManager.ThrowIfForbidden(ProductIntention.Update);
        
        var categoryExists = await _getCategoryStorage.CategoryExists(command.CategoryId, cancellationToken);
        if (!categoryExists)
            throw new Exception("Category does not exists!");
        
        return await _storage.UpdateProduct(command.CategoryId, command.ProductId, command.Name, command.Price,
            cancellationToken);
    }
}