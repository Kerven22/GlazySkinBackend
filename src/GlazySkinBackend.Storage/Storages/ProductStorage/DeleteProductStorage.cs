using GlazySkin.Domain.UseCases.Product.DeleteProduct;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.ProductStorage;

internal class DeleteProductStorage:IDeleteProductStorage
{
    private readonly GlazySkinDbContext _dbContext; 
    public DeleteProductStorage(GlazySkinDbContext dbContext)
    {
        _dbContext = dbContext; 
    }
    public async Task DeleteProduct(Guid categoryId, Guid productId, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .Where(p => p.CategoryId == categoryId && p.ProductId == productId)
            .FirstAsync(cancellationToken);
        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync(cancellationToken); 
    }
}