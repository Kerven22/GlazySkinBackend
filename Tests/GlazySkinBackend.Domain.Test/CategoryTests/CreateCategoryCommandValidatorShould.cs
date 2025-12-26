using FluentAssertions;
using GlazySkin.Domain.UseCases.Category.CreateCategory;
using GlazySkin.Domain.UseCases.Category.GetCategory;

namespace GlazySkinBackend;

public class CreateCategoryCommandValidatorShould
{
    private readonly CreateCategoryCommandValidator sut;

    public CreateCategoryCommandValidatorShould()
    {
        sut = new CreateCategoryCommandValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new CreateCategoryCommand( "Anti-Age");

        yield return new object[] { command with { Name = "" } };
        yield return new object[] { command with { Name = "   " } };
        yield return new object[] { command with { Name = string.Empty } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFauiler_WhenCommandIsInvalid(CreateCategoryCommand categoryCommand)
    {
        var actual = sut.Validate(categoryCommand);
        actual.IsValid.Should().BeFalse(); 
    }

    [Fact]
    public void ReturnSucces_WhenCommandIsValid()
    {
        var actual = sut.Validate(new CreateCategoryCommand("Anit-Age"));
        actual.IsValid.Should().BeTrue(); 

    }
}