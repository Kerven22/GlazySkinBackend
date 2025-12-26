using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkin.Domain.UseCases.Product.UpdateProduc;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.ProductStorage;

internal class UpdateProductStorage:IUpdateProductStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IMapper _mapper; 
    
    public UpdateProductStorage(
        GlazySkinDbContext dbContext, 
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper; 
    }
    public async Task<ProductDto> UpdateProduct(
        Guid categoryId, 
        Guid productId, 
        string name, 
        decimal price, 
        CancellationToken cancellationToken)
    {
        
        var productDto = new ProductDto()
        { 
            Id = productId,
            CategoryId = categoryId,
            Name = name,
            Price = price
        };
        await _dbContext.Products
            .ProjectTo<Product>(_mapper.ConfigurationProvider)
            .FirstAsync(p=>p.ProductId==productId,cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return productDto;
    }
}