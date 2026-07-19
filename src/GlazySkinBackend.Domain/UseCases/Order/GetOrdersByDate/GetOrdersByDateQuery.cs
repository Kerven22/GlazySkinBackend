using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByDate;

public record GetOrdersByDateQuery(DateTimeOffset date):IRequest<IEnumerable<OrderDto>>;