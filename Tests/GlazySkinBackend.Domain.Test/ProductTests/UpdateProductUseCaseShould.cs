using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Product;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Product.UpdateProduc;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend;

public class UpdateProductUseCaseShould
{
    private readonly UpdateProductUseCase sut;
    private readonly ISetup<IIntentionManager, bool> intentionMangagerSetup;
    private readonly Mock<IIntentionManager> intentionManager;

    public UpdateProductUseCaseShould()
    {
        var validator = new Mock<IValidator<UpdateProductCommand>>();
         validator
            .Setup(v => v.ValidateAsync(It.IsAny<UpdateProductCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

         intentionManager = new Mock<IIntentionManager>();
         intentionMangagerSetup = intentionManager.Setup(m => m.IsAllowed(It.IsAny<ProductIntention>()));

         var getCategoryStorage = new Mock<IGetCategoryStorage>();
         var getCategoryStorageSetup =
             getCategoryStorage.Setup(g => g.CategoryExists(It.IsAny<Guid>(), It.IsAny<CancellationToken>()));

         var updateProductStorage = new Mock<IUpdateProductStorage>(); 
         
        
        
        sut = new UpdateProductUseCase(validator.Object, intentionManager.Object, getCategoryStorage.Object, updateProductStorage.Object); 
    }

    [Fact]
    public async Task ThrowIntentionManagerException_WhenActionIsNotAllowed()
    {
        var categoryId = Guid.Parse("E4ED5FAA-2A62-4802-A2BC-790259254295");
        var productId = Guid.Parse("53BF0542-5B7E-4E6B-BDA6-68F163B17771");
        var title = "Anti_Test";
        var price = 50;
        
        var command = new UpdateProductCommand(categoryId, productId, title, price);

        intentionMangagerSetup.Returns(false);

        await sut.Invoking(u => u.Execute(command, CancellationToken.None)).Should()
            .ThrowAsync<IntentionManagerException>();
        intentionManager.Verify(m=>m.IsAllowed(ProductIntention.Update));
    }
}