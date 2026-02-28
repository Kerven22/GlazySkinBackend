using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.DeleteCategory;

internal class DeleteCategoryUseCase:IRequestHandler<DeleteCategoryCommand>
{
    private readonly IValidator<DeleteCategoryCommand> _validator;
    private readonly IIntentionManager _intentionManager;
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IDeleteCategoryStorage _storage;
    
    public DeleteCategoryUseCase(
        IValidator<DeleteCategoryCommand> validator,
        IIntentionManager intentionManager,
        IGetCategoryStorage getCategoryStorage,
        IDeleteCategoryStorage storage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _getCategoryStorage = getCategoryStorage;
        _storage = storage; 
    }
    
    public async Task Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        _intentionManager.ThrowIfForbidden(CategoryIntention.Delete); 

        var categoryExists = await _getCategoryStorage.CategoryExists(command.categoryId, cancellationToken);

        if (!categoryExists)
            throw new Exception("Category isn't exist");

        await _storage.DeleteCategory(command.categoryId, cancellationToken); 
    }
}