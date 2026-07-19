using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByUser;

public record GetOrdersByUserQuery(Guid userId):IRequest<IEnumerable<OrderDto>>;