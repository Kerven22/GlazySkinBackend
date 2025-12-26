using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkin.Domain.UseCases.Product.GetProducts;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.ProductStorage;

internal class GetProductsStorage
    (GlazySkinDbContext _dbContext,
        IMapper _mapper):IGetProductsStorage
{

    public async Task<IEnumerable<ProductDto>> GetProducts(Guid categoryId, CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .Where(p => p.CategoryId == categoryId)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToArrayAsync(cancellationToken);
    }
}