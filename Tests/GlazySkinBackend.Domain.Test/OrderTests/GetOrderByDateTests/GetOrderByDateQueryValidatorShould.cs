using FluentAssertions;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByDate;

namespace GlazySkinBackend.OrderTests.GetOrderByDateTests;

public class GetOrderByDateQueryValidatorShould
{
    private readonly GetOrdersByDateQueryValidator sut;

    public GetOrderByDateQueryValidatorShould()
    {
        sut = new GetOrdersByDateQueryValidator();
    }

    public static IEnumerable<object[]> GetInvalidQuery()
    {
        var command = new GetOrdersByDateQuery(new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero));
        yield return new object[] { command with { date = DateTimeOffset.MinValue } };
    }

    [Theory]
    [MemberData(nameof(GetInvalidQuery))]
    public void ReturnFailure_WhenCommandIsInvalid(GetOrdersByDateQuery query)
    {
        var actual = sut.Validate(query);
        actual.IsValid.Should().BeFalse(); 
    }
}