using GlazySkin.Domain.UseCases.Product.CreateProduct;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Storage.Storages;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.ProductStorage;

internal class CreateProductStorage:ICreateProductStorage
{
    private readonly GlazySkinDbContext _glazySkinDbContext;
    private readonly IGuidFactory _guidFactory; 

    public CreateProductStorage(GlazySkinDbContext glazySkinDbContext, IGuidFactory guidFactory)
    {
        _glazySkinDbContext = glazySkinDbContext;
        _guidFactory = guidFactory; 
    }
    public async Task<ProductDto> CreateProduct(Guid categoryId, string name, decimal price, CancellationToken cancellationToken)
    {
        var productId = _guidFactory.Create;
        var product = new Product()
        {
            CategoryId = categoryId,
            ProductId = productId,
            Name = name,
            Price = price
        }; 
        
        await _glazySkinDbContext.Products.AddAsync(product, cancellationToken);
        await _glazySkinDbContext.SaveChangesAsync(cancellationToken);

        return await _glazySkinDbContext.Products
            .Where(p => p.CategoryId.Equals(categoryId) && p.ProductId.Equals(productId))
            .Select(p=>new ProductDto(){CategoryId = p.CategoryId, Id = p.ProductId, Name = p.Name, Price = p.Price})
            .FirstAsync(cancellationToken);
    }
}