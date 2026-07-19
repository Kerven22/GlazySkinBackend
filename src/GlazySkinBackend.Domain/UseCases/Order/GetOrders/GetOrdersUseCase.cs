using FluentValidation;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

internal class GetOrdersUseCase(
    IValidator<GetOrdersCommand> _validator,
    IGetOrdersStorage _storage):IRequestHandler<GetOrdersCommand, IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        return await _storage.GetOrders(cancellationToken); 
    }
}