using FluentAssertions;
using GlazySkin.Domain.UseCases.Product.GetProduct;

namespace GlazySkinBackend;

public class GetProductQueryValidatorShould
{
    private readonly GetProductQueryValidator sut;

    public GetProductQueryValidatorShould()
    {
        sut = new GetProductQueryValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidQuery()
    {
        var query = new GetProductQuery(Guid.Parse("987DED6D-93CD-467C-9418-4E05A638F695"),
            Guid.Parse("E02AE7E1-1D51-4857-AD94-1EFB0A8B51E7"));

        yield return new object[] { query with { categoryId = Guid.Empty } };
        yield return new object[] { query with { productId = Guid.Empty } };
    }

    [Theory]
    [MemberData(nameof(GetInvalidQuery))]
    public void ReturnFailure_WhenQueryIsInvalid(GetProductQuery query)
    {
        var actual = sut.Validate(query);
        actual.IsValid.Should().BeFalse();
    }
}