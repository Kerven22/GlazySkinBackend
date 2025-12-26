using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkin.Domain.UseCases.Product.GetProduct;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.ProductStorage;

internal class GetProductStorage(
    GlazySkinDbContext _dbContext,
    IMapper _mapper):IGetProductStorage
{
    public async Task<ProductDto?> GetProduct(Guid categoryId, Guid productId, CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .Where(p => p.CategoryId == categoryId && p.ProductId == productId)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}