using FluentValidation;
using GlazySkin.Domain.UseCases.Product.GetProduct;
using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.AddProductToCart;

public class AddProductToCartUseCase(
    IValidator<AddProductToCartCommand> _validator,
    ISender _getProductUseCase,
    IAddProductToCartStorage _storage):IRequestHandler<AddProductToCartCommand,Guid>
{
    public async Task<Guid> Handle(AddProductToCartCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await _getProductUseCase.Send(new GetProductQuery(request.categoryId, request.productId), cancellationToken);
        
        if (product == null)
            throw new Exception("Product is not in databse");

        var productDto = await _storage.GetCartProduct(request.productId, cancellationToken); 
        
        
        return  productDto == null ?
         await _storage.AddProduct(request.cartId, request.productId, product.Price, cancellationToken): 
         await _storage.IncrementToExisingProduct(request.productId, productDto.Price, cancellationToken);
    }
}