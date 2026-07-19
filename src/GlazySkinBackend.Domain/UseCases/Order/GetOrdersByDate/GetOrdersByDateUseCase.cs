using FluentValidation;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByDate;

public class GetOrdersByDateUseCase(
    IValidator<GetOrdersByDateQuery> _validator,
    IGetOrdersStorage _storage)
    :IRequestHandler<GetOrdersByDateQuery,IEnumerable<OrderDto>>
{
    public async Task<IEnumerable<OrderDto>> Handle(GetOrdersByDateQuery request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken); 
         return await _storage.GetOrdersInDay(request.date, cancellationToken); 
    }
}