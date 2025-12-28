using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.Order;

namespace GlazySkin.Domain.UseCases.Order.DeleteOreder;

internal class DeleteOrderUseCase:IDeleteOrderUseCase
{
    private readonly IValidator<DeleteOrderCommand> _validator;
    private readonly IIntentionManager _intentionManager; 
    private readonly IDeleteOrderStorage _storage; 
    public DeleteOrderUseCase(
        IValidator<DeleteOrderCommand> validator,
        IIntentionManager intentionManager,
        IDeleteOrderStorage storage)
    {
        _validator = validator;
        _intentionManager = intentionManager; 
        _storage = storage; 
    }
    public async Task<bool> Execute(DeleteOrderCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        _intentionManager.ThrowIfForbidden(OrederIntention.Delete);
        
        //TODO check order exist
        
        await _storage.DeleteOrder(command.OrderId);
        
        return true;
    }
}