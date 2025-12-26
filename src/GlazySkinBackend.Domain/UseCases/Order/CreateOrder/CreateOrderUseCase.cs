using FluentValidation;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

internal class CreateOrderUseCase:ICreateOrderUseCase
{
    private readonly IValidator<CreateOrderCommand> _validator;
    private readonly IGetOrderStorage _storage; 
    public CreateOrderUseCase(
        IValidator<CreateOrderCommand> validator,
        IGetOrderStorage storage)
    {
        _validator = validator;
        _storage = storage; 
    }
    public async Task<OrderDto> Execute(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        throw new NotImplementedException();
    }
}