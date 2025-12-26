using FluentValidation;

namespace GlazySkin.Domain.UseCases.Order.DeleteOreder;

internal class DeleteOrderUseCase:IDeleteOrderUseCase
{
    private readonly IValidator<DeleteOrderCommand> _validator;
    private readonly IDeleteOrderStorage _storage; 
    public DeleteOrderUseCase(
        IValidator<DeleteOrderCommand> validator,
        IDeleteOrderStorage storage)
    {
        _validator = validator; 
        _storage = storage; 
    }
    public async Task<bool> Execute(DeleteOrderCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        //TODO IntentionManager
        //TODO check order exist
        await _storage.DeleteOrder(command.OrderId);
        return true;
    }
}