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
        
        var product = await _dbContext.Products
            .Where(p=>p.CategoryId == categoryId && p.ProductId == productId)
            .FirstAsync(cancellationToken);

        product.Name = name;
        product.Price = price; 
        
        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductDto>(product); 
    }
}