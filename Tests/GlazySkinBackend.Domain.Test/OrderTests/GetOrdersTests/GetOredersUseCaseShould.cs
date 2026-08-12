using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.OrderTests.GetOrdersTests;

public class GetOredersUseCaseShould
{
    private readonly GetOrdersUseCase sut;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;

    public GetOredersUseCaseShould()
    {
        var _validation = new Mock<IValidator<GetOrdersQuery>>();
        var _intentionManager = new Mock<IIntentionManager>(); 
        var _getOrderStorage = new Mock<IGetOrdersStorage>();
        
        sut = new GetOrdersUseCase(_validation.Object, _intentionManager.Object, _getOrderStorage.Object);

        var _validationSetup = _validation
            .Setup(v => v.ValidateAsync(It.IsAny<GetOrdersQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _intentionManagerSetup = _intentionManager.Setup(i => i.IsAllowed(It.IsAny<OrderIntention>())); 
    }

    [Fact]
    public void ThrowIntentionManagerException_WhenIntentionIsNotAllowed()
    {
        _intentionManagerSetup.Returns(false);
        sut.Invoking(o => o.Handle(new GetOrdersQuery(), CancellationToken.None)).Should()
            .ThrowAsync<IntentionManagerException>(); 
    }
}