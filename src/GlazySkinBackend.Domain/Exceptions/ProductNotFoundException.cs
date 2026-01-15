namespace GlazySkin.Domain.UseCases.Exceptions;

public class ProductNotFoundException:DomainException
{
    public ProductNotFoundException(Guid productId):base(DomainErrorCode.Forbidden, $"Product not found with Id: {productId}")
    {

    }
}