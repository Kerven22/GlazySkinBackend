namespace GlazySkin.Domain.UseCases.Product.DeleteProduct;

public interface IDeleteProductUseCase
{
    Task Execute(DeleteProductCommand command, CancellationToken cancellationToken); 
}