using AutoMapper;
using GlazySkin.Domain.Models;
using GlazySkin.Domain.UseCases.Cart.GetProductsFromCart;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CartStorage;

internal class GetProductsFromCartStorage(
    IMapper _mapper,
    GlazySkinDbContext _dbContext):IGetProductsFromCartStorage
{
    public async Task<IEnumerable<CartProductDto>> GetProductsFromCart(Guid cartId, CancellationToken cancellationToken)
    {
            return await _dbContext.CartProducts
                .Where(cp => cp.CartId == cartId)
                .Select(p=> new CartProductDto()
                {
                    IdProduct = p.Product.ProductId,
                    Name = p.Product.Name,
                    Unit_Price = p.Product.Price,
                    Quantity = p.Quantity,
                    Price = p.Price
                    
                })
                .ToArrayAsync(cancellationToken);
    }
}