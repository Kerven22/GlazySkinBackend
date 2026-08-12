using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByDate;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.OrderTests.GetOrderByDateTests;

public class GetOrderByDateUseCaseShould
{
    private readonly GetOrdersByDateUseCase sut;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;

    public GetOrderByDateUseCaseShould()
    {
        var _validation = new Mock<IValidator<GetOrdersByDateQuery>>();
        var _intentionManager = new Mock<IIntentionManager>(); 
        var _getOrdersStorage = new Mock<IGetOrdersStorage>(); 
        
        sut = new GetOrdersByDateUseCase(_validation.Object,_intentionManager.Object, _getOrdersStorage.Object);

        var _validationSetup = _validation
            .Setup(v => v.ValidateAsync(It.IsAny<GetOrdersByDateQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _intentionManagerSetup = _intentionManager.Setup(i => i.IsAllowed(It.IsAny<OrderIntention>()));
    }

    [Fact]
    public void ThrowIntentionManagerException_WhenIntentionIsNotAllowed()
    {
        var query = new GetOrdersByDateQuery(new DateTimeOffset(2026, 3, 24, 4, 23, 58, 34, TimeSpan.Zero)); 
        _intentionManagerSetup.Returns(false);
        sut.Invoking(o => o.Handle(query, CancellationToken.None)).Should().ThrowAsync<IntentionManagerException>(); 
    }
}