using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkin.Domain.UseCases.Cart.GetProducts;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CartStorage;

internal class GetProductsStorageForCart(
    IMapper _mapper,
    GlazySkinDbContext _dbContext):IGetProductsStorage
{
    public async Task<IEnumerable<ProductDto>> GetProductsFromCart(Guid cartId, CancellationToken cancellationToken)
    {
        return _mapper.Map<IEnumerable<ProductDto>>(
            await _dbContext.CartProducts.Select(cp => cp.CartId == cartId)
                .ToArrayAsync(cancellationToken)); 
    }
}