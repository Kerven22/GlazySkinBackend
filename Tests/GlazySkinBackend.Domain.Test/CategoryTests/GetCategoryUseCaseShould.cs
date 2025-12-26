using FluentAssertions;
using FluentValidation;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Exceptions;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend;

public class GetCategoryUseCaseShould
{
    private readonly GetCategoryUseCase sut;
    private readonly ISetup<IGetCategoryStorage, Task<CategoryDto>> storageSetup;


    public GetCategoryUseCaseShould()
    {

        var storage = new Mock<IGetCategoryStorage>();
        var validtor = new Mock<IValidator<GetCategoryCommand>>(); 
        storageSetup = storage.Setup(c => c.GetGategory(It.IsAny<Guid>(), It.IsAny<CancellationToken>())); 
        sut = new GetCategoryUseCase(validtor.Object, storage.Object); 
    }

    [Fact]
    public void ThrowNotFoundCategoryException_WhenNotMatchingCategory()
    {
        var category = new CategoryDto()
        {
            Id = Guid.Parse("cf83f0e9-b3b5-4414-99c1-87abad8d5a03"),
            Name = "Anti-Sun"
        };
        
        storageSetup.ReturnsAsync(category);
        
        sut.Invoking(c => c.Execute(new GetCategoryCommand(Guid.Parse("b02b3b93-c35a-4e23-a890-e25ed54e187f")), CancellationToken.None))
            .Should().ThrowAsync<CategoryNotFoundException>(); 
    }
}