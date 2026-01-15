using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Product;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Product.CreateProduct;
using GlazySkin.Domain.UseCases.ProductUseCases.Models;
using GlazySkinBackend.Domain.Models;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend;

public class CreateProductUseCaseShould
{
    private readonly CreateProductUseCase sut;
    private readonly ISetup<ICreateProductStorage, Task<ProductDto>> stroageSetup;
    private readonly ISetup<IValidator<CreateProductCommand>, ValidationResult> validatorSetup;
    private readonly ISetup<IGetCategoryStorage, Task<bool>> categoryExist;
    private readonly Mock<IIntentionManager> intentionManager;

    public CreateProductUseCaseShould()
    {
        var storage = new Mock<ICreateProductStorage>();
        intentionManager = new Mock<IIntentionManager>(); 
        var validator = new Mock<IValidator<CreateProductCommand>>();
        var getCategoryExists = new Mock<IGetCategoryStorage>();

        stroageSetup = storage.Setup(s =>
            s.CreateProduct(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()));
        validatorSetup = validator.Setup(s => s.Validate(It.IsAny<CreateProductCommand>()));
        categoryExist = getCategoryExists.Setup(s => s.CategoryExists(It.IsAny<Guid>(), It.IsAny<CancellationToken>())); 
        sut = new CreateProductUseCase(validator.Object,intentionManager.Object, storage.Object, getCategoryExists.Object); 
    }

    [Fact]
    public async Task ThrowIntentionManagerException_WhenActionIsNotAllowed()
    {
        var categoryId = Guid.Parse("981B46EB-F39F-4455-B24A-C2126A672BDE");
        var title = "Anti_Test";
        var price = 50;
        
        var command = new CreateProductCommand(categoryId, title, price);

        await sut.Invoking(s => s.Execute(command, CancellationToken.None))
            .Should().ThrowAsync<IntentionManagerException>(); 
        
        intentionManager.Verify(m=>m.IsAllowed(ProductIntention.Create));
    }
    
    
    [Fact]
    public void ThrowCategoryNotFoundException_WhenNotFoundMatchingCategory()
    {
        validatorSetup.Returns(new ValidationResult());
        categoryExist.ReturnsAsync(false);

        var categoryId = Guid.Parse("e2696844-3c74-4a0b-8468-19d910e9a6ed");
        var actual = sut.Invoking(cp => cp.Execute(new CreateProductCommand(categoryId,"Anti-Age", 23.4m), CancellationToken.None));
        actual.Should().ThrowAsync<CategoryNotFoundException>(); 
    }

    [Fact]
    public void SuccessfullyCreatedProduct_WhenAllInputCorrect()
    {
        var categoryId = Guid.Parse("f62dc957-fa1a-4a37-bdeb-2b3097ccb1e7");
        var productDto = new ProductDto() { Id = Guid.Parse("7d93cb55-57db-40a5-ba1a-82b249a4c8bb"), CategoryId = categoryId ,Name = "Anti-Age", Price = 23.4m };

        var productCommand = new CreateProductCommand(categoryId,"Anti-Age", 23.4m); 

        stroageSetup.ReturnsAsync(productDto);

        var actual = sut.Invoking(cp =>
            cp.Execute(productCommand, CancellationToken.None));
    }
}