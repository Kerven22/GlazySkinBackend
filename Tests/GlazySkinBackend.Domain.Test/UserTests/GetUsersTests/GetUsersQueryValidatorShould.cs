using FluentAssertions;
using GlazySkin.Domain.UseCases.User.GetUsers;

namespace GlazySkinBackend.UserTests.GetUsersTests;

public class GetUsersQueryValidatorShould
{
    private readonly GetUsersQueryValidator sut;

    public GetUsersQueryValidatorShould()
    {
        sut = new GetUsersQueryValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new GetUsersQuery(1, 1);
        yield return new object[] { command with { Skip = -1 } }; 
        yield return new object[] { command with { Take = -1 } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailure_WhenCommandIsInvalid(GetUsersQuery query)
    {
        var actual = sut.Validate(query);
        actual.IsValid.Should().BeFalse(); 
    }
}