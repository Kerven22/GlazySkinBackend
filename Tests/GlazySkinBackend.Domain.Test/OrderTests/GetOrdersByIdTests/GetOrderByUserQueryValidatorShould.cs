using FluentAssertions;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByUser;
using Moq;

namespace GlazySkinBackend.OrderTests.GetOrdersByIdTests;

public class GetOrderByUserQueryValidatorShould
{
    private readonly GetOrdersByUserQueryValidator sut;

    public GetOrderByUserQueryValidatorShould()
    {
        sut = new GetOrdersByUserQueryValidator();
    }

    public static IEnumerable<object[]> GetInvalidQuery()
    {
        var query = new GetOrdersByUserQuery(Guid.Parse("AA461367-343A-4D7D-AC0C-BC822373E9D9"));

        yield return new object[] { query with { userId = Guid.Empty } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidQuery))]
    public void ReturnFailure_WhenQueryIsInvalid(GetOrdersByUserQuery query)
    {
        var actual = sut.Validate(query);
        actual.IsValid.Should().BeFalse(); 
    }
}