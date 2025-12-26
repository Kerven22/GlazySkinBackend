using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Product.UpdateProduc;

public interface IUpdateProductStorage
{
    Task<ProductDto> UpdateProduct(Guid categoryId, Guid productId, string name, decimal price, CancellationToken cancellationToken); 
}