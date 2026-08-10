using FluentValidation;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.GetOrders;

internal class GetOrdersUseCase(
    IValidator<GetOrdersQuery> _validator,
    IGetOrdersStorage _storage):IRequestHandler<GetOrdersQuery, IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        return await _storage.GetOrders(cancellationToken); 
    }
}