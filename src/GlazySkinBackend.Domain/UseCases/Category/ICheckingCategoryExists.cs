using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Category;

public interface ICheckingCategoryExists
{
    Task<bool> WithName(string name, CancellationToken cancellationToken);
    Task<bool> WithId(Guid categoryId, CancellationToken cancellationToken); 
}

public static class Check
{
    public static async Task ThrowIfExists(this ICheckingCategoryExists category, string name,
        CancellationToken cancellationToken)
    {
        if (await category.WithName(name, cancellationToken))
            throw new CategoryExistsWithNameException(name); 
    }

    public static async Task ThrowIfDoesntExists(this ICheckingCategoryExists category, Guid categoryId,
        CancellationToken cancellationToken)
    {
        if (!await category.WithId(categoryId, cancellationToken))
            throw new CategoryNotFoundException(categoryId); 
    }
}