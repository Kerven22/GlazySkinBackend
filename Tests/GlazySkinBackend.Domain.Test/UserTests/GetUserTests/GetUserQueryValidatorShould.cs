using FluentAssertions;
using GlazySkin.Domain.UseCases.User.GetUser;

namespace GlazySkinBackend.UserTests.GetUserTests;

public class GetUserQueryValidatorShould
{
    private readonly GetUserQueryValidator sut;

    public GetUserQueryValidatorShould()
    {
        sut = new GetUserQueryValidator(); 
    }

    [Fact]
    public void ReturnFailure_WhenQueryIsInvalid()
    {
        var query = new GetUserQuery(Guid.Empty);
        var actual = sut.Validate(query);
        actual.IsValid.Should().BeFalse(); 
    }
}