using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.GetProducts;

public record GetProductsCommand(Guid cartId):IRequest<IEnumerable<ProductDto>>;