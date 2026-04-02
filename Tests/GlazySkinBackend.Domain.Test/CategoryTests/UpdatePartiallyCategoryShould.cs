using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.UpdateCategoryPartially;
using Moq;

namespace GlazySkinBackend;

public class UpdatePartiallyCategoryShould
{
    private readonly UpdateCategoryPatiallyUseCase sut;

    public UpdatePartiallyCategoryShould()
    {
        var updateCategoryPartiallyStorage = new Mock<IUpdateCategoryPartiallyStorage>();
        sut = new UpdateCategoryPatiallyUseCase(updateCategoryPartiallyStorage.Object); 
    }


    [Fact]
    public async Task ThrowNotFoundCategoryException()
    {
        
    }
}