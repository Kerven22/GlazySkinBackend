using AutoMapper;
using GlazySkin.Domain.Models;
using GlazySkin.Domain.UseCases.Cart.AddProductToCart;
using GlazySkinBackend.Storage.Storages;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CartStorage;

internal class AddProductToCartStorage(
    GlazySkinDbContext _dbContext, 
    IMapper _mapper,
    IGuidFactory _guidFactory):IAddProductToCartStorage
{
    public async Task<Guid> AddProduct(Guid cartId, Guid productId, decimal price, CancellationToken cancellationToken)
    {
        var cartProductId = _guidFactory.Create; 
        var product = new CartProduct()
        {
            CartProductId = cartProductId,
            CartId = cartId,
            ProductId = productId,
            Price = price,
            Quantity = 1
        };

        await _dbContext.CartProducts.AddAsync(product, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return cartProductId; 
    }

    public async Task<Guid> IncrementToExisingProduct(Guid productId, decimal price, CancellationToken cancellationToken)
    {
        var cartProduct = await _dbContext.CartProducts.FirstOrDefaultAsync(c =>
            c.ProductId == productId, cancellationToken);

        cartProduct.Quantity += 1;

        cartProduct.Price = cartProduct.Quantity * price; 
        
        await _dbContext.SaveChangesAsync(cancellationToken);
        return cartProduct.CartProductId; 
    }


    public async Task<CartProductDto?> GetCartProduct(Guid productId, CancellationToken cancellationToken)
    {
        var cartProduct = await _dbContext.CartProducts
            .FirstOrDefaultAsync(c =>  c.ProductId == productId, cancellationToken);
        return _mapper.Map<CartProductDto?>(cartProduct);
    }
}