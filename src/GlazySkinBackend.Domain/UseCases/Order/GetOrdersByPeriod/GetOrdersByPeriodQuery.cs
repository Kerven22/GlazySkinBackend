using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByPeriod;

public record GetOrdersByPeriodQuery(DateTimeOffset StartDate, DateTimeOffset EndDate):IRequest<IEnumerable<OrderDto>>;