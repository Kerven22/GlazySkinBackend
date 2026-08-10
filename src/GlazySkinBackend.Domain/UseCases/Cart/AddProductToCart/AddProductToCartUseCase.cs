using FluentValidation;
using GlazySkin.Domain.UseCases.Cart.GetProdcutFromCart;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Product.GetProduct;
using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.AddProductToCart;

public class AddProductToCartUseCase(
    IValidator<AddProductToCartCommand> _validator,
    ISender _getProductUseCase,
    IGetProductFromCartStorage _getProductFromCartStorage,
    IAddProductToCartStorage _storage):IRequestHandler<AddProductToCartCommand,Guid>
{
    public async Task<Guid> Handle(AddProductToCartCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await _getProductUseCase.Send(new GetProductQuery(request.categoryId, request.productId), cancellationToken);

        if (product == null)
            throw new ProductNotFoundException(request.productId); 

        var productDto = await _getProductFromCartStorage.GetCartProduct(request.cartId, request.productId, cancellationToken); 
        
        
        return  productDto == null ?
         await _storage.AddProduct(request.cartId, request.productId, product.Price, cancellationToken): 
         await _storage.IncrementToExisingProduct(request.cartId, request.productId, productDto.Price, cancellationToken);
    }
}