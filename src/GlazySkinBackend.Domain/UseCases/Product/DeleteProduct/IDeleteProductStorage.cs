namespace GlazySkin.Domain.UseCases.Product.DeleteProduct;

public interface IDeleteProductStorage
{
    Task DeleteProduct(Guid categoryId, Guid productId, CancellationToken cancellationToken); 
}