using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.CreateCategory;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Exceptions;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend;

public class CreateCategoryUseCaseShould
{
    private readonly CreateCategoryUseCase sut;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;
    private readonly Mock<IIntentionManager> intentionManager;
    private readonly Mock<ICheckingCategoryExists> _checkCategoryExist;
    private readonly ISetup<ICheckingCategoryExists, Task<bool>> _checkCategoryExistSetup;


    public CreateCategoryUseCaseShould()
    {
        var validator = new Mock<IValidator<CreateCategoryCommand>>();
        intentionManager = new Mock<IIntentionManager>();
        _checkCategoryExist = new Mock<ICheckingCategoryExists>(); 
        var createCategoryStorage = new Mock<ICreateCategoryStorage>();

        validator.Setup(c =>
                c.ValidateAsync(It.IsAny<CreateCategoryCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _intentionManagerSetup = intentionManager.Setup(m => m.IsAllowed(It.IsAny<CategoryIntention>()));
        
        _checkCategoryExistSetup =
            _checkCategoryExist.Setup(c => c.WithName(It.IsAny<string>(), It.IsAny<CancellationToken>())); 
        
        sut = new CreateCategoryUseCase(validator.Object, intentionManager.Object, _checkCategoryExist.Object, createCategoryStorage.Object); 
    }
    
    [Fact]
    public async Task ThrowIntentionManagerException_WhenActionIsNotAllowed()
    {
        var command = new CreateCategoryCommand("Anti_Test");
        _intentionManagerSetup.Returns(false);

        await sut.Invoking(c => c.Handle(command, CancellationToken.None)).Should()
            .ThrowAsync<IntentionManagerException>();
        intentionManager.Verify(i=>i.IsAllowed(CategoryIntention.Create));
    }

    [Fact]
    public void ThrowCartExistsException_WhenCartExistInDatabse()
    {
        var command = new CreateCategoryCommand("Anti_Test");
        
        _intentionManagerSetup.Returns(true);
        _checkCategoryExistSetup.ReturnsAsync(false);
        
        sut.Invoking(c => c.Handle(command, CancellationToken.None)).Should()
            .ThrowAsync<CategoryExistsWithNameException>(); 
        
       _checkCategoryExist.Verify(c=>c.WithName(command.Name, It.IsAny<CancellationToken>()), Times.Once);
    }
}