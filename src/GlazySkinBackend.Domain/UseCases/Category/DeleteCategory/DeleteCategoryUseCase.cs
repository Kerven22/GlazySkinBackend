using FluentValidation;
using GlazySkin.Domain.UseCases.Category.GetCategory;

namespace GlazySkin.Domain.UseCases.Category.DeleteCategory;

internal class DeleteCategoryUseCase:IDeleteCategoryUseCase
{
    private readonly IValidator<DeleteCategoryCommand> _validator;
    private readonly IGetCategoryStorage _getCategoryStorage;
    private readonly IDeleteCategoryStorage _storage;
    
    public DeleteCategoryUseCase(
        IValidator<DeleteCategoryCommand> validator,
        IGetCategoryStorage getCategoryStorage,
        IDeleteCategoryStorage storage)
    {
        _validator = validator;
        _getCategoryStorage = getCategoryStorage;
        _storage = storage; 
    }
    
    public async Task Execute(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        //TODO INTENTIONMANAGER check whu try to delete

        var categoryExists = await _getCategoryStorage.CategoryExists(command.categoryId, cancellationToken);

        if (!categoryExists)
            throw new Exception("Category isn't exist");

        await _storage.DeleteCategory(command.categoryId, cancellationToken); 
    }
}