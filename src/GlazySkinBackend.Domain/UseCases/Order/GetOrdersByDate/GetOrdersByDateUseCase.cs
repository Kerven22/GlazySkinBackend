using FluentValidation;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByDate;

public class GetOrdersByDateUseCase(
    IValidator<GetOrdersByDateQuery> _validator,
    IIntentionManager _intentionManager,
    IGetOrdersStorage _storage)
    :IRequestHandler<GetOrdersByDateQuery,IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersByDateQuery request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        _intentionManager.ThrowIfForbidden(OrderIntention.Get);
        return await _storage.GetOrdersByDate(request.date, cancellationToken); 
    }
}