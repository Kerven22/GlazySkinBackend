using FluentValidation;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.GetProducts;

public class GetProductUseCase(
    IValidator<GetProductsCommand> _validator,
    IGetProductsStorage _storage):IRequestHandler<GetProductsCommand, IEnumerable<ProductDto>>
{
    public async Task<IEnumerable<ProductDto>> Handle(GetProductsCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        return await _storage.GetProductsFromCart(request.cartId, cancellationToken);
    }
}