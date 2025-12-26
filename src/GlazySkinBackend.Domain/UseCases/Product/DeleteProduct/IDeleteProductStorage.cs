namespace GlazySkin.Domain.UseCases.Product.DeleteProduct;

public interface IDeleteProductStorage
{
    void DeleteProduct(Guid categoryId, Guid productId); 
}