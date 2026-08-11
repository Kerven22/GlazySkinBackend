using FluentAssertions;
using GlazySkin.Domain.UseCases.Category.GetCategory;

namespace GlazySkinBackend;

public class GetCategoryQueryValidatorShould
{
    private readonly GetCategoryQueryValidator sut;

    public GetCategoryQueryValidatorShould()
    {
        sut = new GetCategoryQueryValidator();
    }

    public static IEnumerable<object[]> GetInvalidQuery()
    {
        var getCategoryQuery = new GetCategoryQuery(Guid.Parse("0C36A04F-D269-4838-A35B-7E46851AF301"));

        yield return new object[] { getCategoryQuery with { CategoryId = Guid.Empty } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidQuery))]
    public void ReturnFailer_WhenCommandIsInvalid(GetCategoryQuery query)
    {
        var actual = sut.Validate(query);
        actual.IsValid.Should().BeFalse(); 
    }
}