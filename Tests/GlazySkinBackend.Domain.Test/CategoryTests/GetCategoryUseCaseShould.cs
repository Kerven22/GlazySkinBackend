using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend;

public class GetCategoryUseCaseShould
{
    private readonly GetCategoryUseCase sut;
    private readonly ISetup<IIntentionManager, bool> intentionManagerSetup;
    private readonly ISetup<IGetCategoryStorage, Task<bool>> storageSetup;

    public GetCategoryUseCaseShould()
    {
        var storage = new Mock<IGetCategoryStorage>();
        var intentionManager = new Mock<IIntentionManager>();
        var validator = new Mock<IValidator<GetCategoryCommand>>();

        var validationSetup = validator
            .Setup(v => v.ValidateAsync(It.IsAny<GetCategoryCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult()); 
        intentionManagerSetup = intentionManager.Setup(m => m.IsAllowed(It.IsAny<CategoryIntention>())); 
        
        storageSetup = storage.Setup(c => c.CategoryExists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())); 
        sut = new GetCategoryUseCase(validator.Object,intentionManager.Object, storage.Object); 
    }

    [Fact]
    public async Task ThrowIntentionManagerException_WhenActionIsNotAllowed()
    {
        var command = new GetCategoryCommand(Guid.Parse("b02b3b93-c35a-4e23-a890-e25ed54e187f"));
        
        intentionManagerSetup.Returns(false);
        
         await sut.Invoking(c => c.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<IntentionManagerException>();
    }
    
    [Fact]
    public async Task ThrowNotFoundCategoryException_WhenNoMatchingCategory()
    {
        var command = new GetCategoryCommand(Guid.Parse("b02b3b93-c35a-4e23-a890-e25ed54e187f"));
        
        intentionManagerSetup.Returns(true);
        
        await sut.Invoking(c => c.Handle( command, CancellationToken.None))
            .Should().ThrowAsync<CategoryNotFoundException>(); 
    }
}