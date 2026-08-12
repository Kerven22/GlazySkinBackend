using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.DeleteCategory;

internal class DeleteCategoryUseCase(        
    IValidator<DeleteCategoryCommand> _validator,
    IIntentionManager _intentionManager,
    ICheckingCategoryExists checkingCategoryExists,
    IDeleteCategoryStorage _storage):IRequestHandler<DeleteCategoryCommand>
{

    
    public async Task Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        _intentionManager.ThrowIfForbidden(CategoryIntention.Delete);

        await checkingCategoryExists.ThrowIfDoesntExists(command.categoryId, cancellationToken); 

        await _storage.DeleteCategory(command.categoryId, cancellationToken); 
    }
}