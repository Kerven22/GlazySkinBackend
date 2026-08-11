using FluentAssertions;
using GlazySkin.Domain.UseCases.Order;

namespace GlazySkinBackend.OrderTests.GetOrderTests;

public class GetOrderQueryValidatorShould
{
    private readonly GetOrderQueryValidator sut;

    public GetOrderQueryValidatorShould()
    {
        sut = new GetOrderQueryValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidQuery()
    {
        var query = new GetOrderQuery(Guid.Parse("C288E524-190F-4AC6-A94B-D859FA6CB214"),
            Guid.Parse("9195CCA0-EEFB-4508-A8D2-E2D5EBC5CD01"));

        yield return new object[] { query with { userId = Guid.Empty } };
        yield return new object[] { query with { OderId = Guid.Empty } };
    }

    [Theory]
    [MemberData(nameof(GetInvalidQuery))]
    public void ReturnFailure_WhenQueryIsInvalid(GetOrderQuery query)
    {
        var actual = sut.Validate(query);
        actual.IsValid.Should().BeFalse(); 
    }
    
}