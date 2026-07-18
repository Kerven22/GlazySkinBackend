using AutoMapper;
using GlazySkin.Domain.Models;
using GlazySkin.Domain.UseCases.Cart.GetProdcutFromCart;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CartStorage;

public class GetProductFromCartStorage(
    IMapper _mapper, 
    GlazySkinDbContext _dbContext):IGetProductFromCartStorage
{
    public async Task<CartProductDto?> GetCartProduct(Guid cartId, Guid productId, CancellationToken cancellationToken)
    {
        var cartProduct = await _dbContext.CartProducts
            .FirstOrDefaultAsync(c => c.CartId == cartId &&  c.ProductId == productId, cancellationToken);
        return _mapper.Map<CartProductDto?>(cartProduct);
    }
}