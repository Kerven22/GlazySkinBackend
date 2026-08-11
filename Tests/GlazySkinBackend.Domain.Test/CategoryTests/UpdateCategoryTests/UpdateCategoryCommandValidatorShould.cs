using FluentAssertions;
using GlazySkin.Domain.UseCases.Category.UpdateCategory;

namespace GlazySkinBackend;

public class UpdateCategoryCommandValidatorShould
{
    private readonly UpdateCategoryCommandValidator sut;

    public UpdateCategoryCommandValidatorShould()
    {
        sut = new UpdateCategoryCommandValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new UpdateCategoryCommand(Guid.Parse("F44773EE-BA5A-4982-AE2A-8F491D4FC2E6"), "HelloWorld!"); 
        yield return new object[] { command with { categoyId = Guid.Empty } };
        yield return new object[] { command with { title = string.Empty } }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailure_WhenCommandIsInvalid(UpdateCategoryCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse(); 
    }
}