using FluentValidation;
using GlazySkin.Domain.UseCases.Category.GetCategory;

namespace GlazySkin.Domain.UseCases.Product.DeleteProduct;

internal class DeleteProductUseCase:IDeleteProductUseCase
{
    private readonly IValidator<DeleteProductCommand> _validator;
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IDeleteProductStorage _storage;

    public DeleteProductUseCase(
        IValidator<DeleteProductCommand> validator,
        IGetCategoryStorage getCategoryStorage,
        IDeleteProductStorage storage)
    {
        _validator = validator;
        _getCategoryStorage = getCategoryStorage;
        _storage = storage;

    }
    public async Task Execute(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        //TODO IntentionManager

        var categoryExists = await _getCategoryStorage.CategoryExists(command.CategoryId, cancellationToken);
        if (!categoryExists)
            throw new Exception("Category doesn't exists"); 
        
        //TODO check product exist
        
        _storage.DeleteProduct(command.CategoryId, command.ProductId);
    }
}