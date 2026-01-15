namespace GlazySkin.Domain.UseCases.Exceptions;

public class CategoryNotFoundException:DomainException
{
    public CategoryNotFoundException(Guid Id) : base(DomainErrorCode.Forbidden, $"Category with Id:{Id} was not found!") { }
}