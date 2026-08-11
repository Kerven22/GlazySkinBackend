using FluentAssertions;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByPeriod;

namespace GlazySkinBackend.OrderTests.GetOrderByPeriodTests;

public class GetOrderByPeriodQueryValidatorShould
{
    private readonly GetOrdersByPeriodQueryValidator sut;

    public GetOrderByPeriodQueryValidatorShould()
    {
        sut = new GetOrdersByPeriodQueryValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidQuery()
    {
        var startDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero); 
        var endDate = new DateTimeOffset(2026, 1, 31, 23, 59, 59, TimeSpan.Zero); 

        var query = new GetOrdersByPeriodQuery(startDate, endDate);

        yield return new object[] { query with { StartDate = DateTimeOffset.UtcNow.AddDays(1) } };
        yield return new object[] { query with { StartDate = DateTimeOffset.MinValue }};
        
        yield return new object[] { query with { EndDate = new DateTimeOffset(2025, 6, 6, 22, 59, 59, TimeSpan.Zero)}};
        
    }

    [Theory]
    [MemberData(nameof(GetInvalidQuery))]
    public void RuturnFailure_WhenQueryIsInvalid(GetOrdersByPeriodQuery query)
    {
        var actul = sut.Validate(query);
        actul.IsValid.Should().BeFalse(); 
    }
}