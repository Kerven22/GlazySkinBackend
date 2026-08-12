namespace GlazySkin.Domain.UseCases.Exceptions;

public class CategoryExistsWithNameException:DomainException
{
    public CategoryExistsWithNameException(string name) : base(DomainErrorCode.Forbidden, $"Category with name {name} already exist in database")
    {
    }
}