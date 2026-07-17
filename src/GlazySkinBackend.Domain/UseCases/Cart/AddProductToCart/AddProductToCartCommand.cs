using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.AddProductToCart;

public record AddProductToCartCommand(Guid cartId, Guid categoryId, Guid productId) : IRequest<Guid>; 