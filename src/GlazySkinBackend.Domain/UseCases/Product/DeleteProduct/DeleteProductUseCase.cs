using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Product;
using MediatR;

namespace GlazySkin.Domain.UseCases.Product.DeleteProduct;

internal class DeleteProductUseCase:IRequestHandler<DeleteProductCommand>
{
    private readonly IValidator<DeleteProductCommand> _validator;
    private readonly IIntentionManager _intentionManager;
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IDeleteProductStorage _storage;

    public DeleteProductUseCase(
        IValidator<DeleteProductCommand> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage,
        IDeleteProductStorage storage)
    {
        _validator = validator;
        _intentionManager = intentionManager;
        _getCategoryStorage = getCategoryStorage;
        _storage = storage;

    }
    public async Task Handle (DeleteProductCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        _intentionManager.ThrowIfForbidden(ProductIntention.Delete); 

        var categoryExists = await _getCategoryStorage.CategoryExists(command.CategoryId, cancellationToken);
        if (!categoryExists)
            throw new Exception("Category doesn't exists"); 
        
        //TODO check product exist
        
        await _storage.DeleteProduct(command.CategoryId, command.ProductId, cancellationToken);
    }
}