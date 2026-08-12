using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByPeriod;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.OrderTests.GetOrderByPeriodTests;

public class GetOrderByPeriodUseCaseShould
{
    private readonly GetOrdersByPeriodUseCase sut;
    private readonly ISetup<IIntentionManager, bool> _intentionManagerSetup;

    public GetOrderByPeriodUseCaseShould()
    {
        var _validator = new Mock<IValidator<GetOrdersByPeriodQuery>>();
        var _intentionManager = new Mock<IIntentionManager>();
        var _getOrderStorge = new Mock<IGetOrdersStorage>(); 
        
        sut = new GetOrdersByPeriodUseCase(_validator.Object,_intentionManager.Object, _getOrderStorge.Object);

        var _validationSetup = _validator
            .Setup(v => v.ValidateAsync(It.IsAny<GetOrdersByPeriodQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _intentionManagerSetup = _intentionManager.Setup(i => i.IsAllowed(It.IsAny<OrderIntention>())); 
    }

    [Fact]
    public void ThrowIntentionManagerException_WhenIntentionIsNotAllowed()
    {
        var startDate = new DateTimeOffset();
        var endDate = new DateTimeOffset(); 
        var query = new GetOrdersByPeriodQuery(startDate, endDate); 
        _intentionManagerSetup.Returns(false);
        sut.Invoking(o => o.Handle(query, CancellationToken.None)).Should().ThrowAsync<IntentionManagerException>(); 
    }
    
}