using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

internal class CreateOrderUseCase:IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IValidator<CreateOrderCommand> _validator;
    private readonly IIntentionManager _intentionManager;
    private readonly ICreateOrderStorage _storage; 
    public CreateOrderUseCase(
        IValidator<CreateOrderCommand> validator,
        IIntentionManager intentionManager, 
        ICreateOrderStorage storage)
    {
        _validator = validator;
        _intentionManager = intentionManager;
        _storage = storage; 
    }
    public async Task<OrderDto> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        
        _intentionManager.ThrowIfForbidden(OrederIntention.Create);
        
        return await _storage.CreateOrder(command.UserId, command.CategoryId, command.ProductId, command.CartId,
            cancellationToken); 
    }
}