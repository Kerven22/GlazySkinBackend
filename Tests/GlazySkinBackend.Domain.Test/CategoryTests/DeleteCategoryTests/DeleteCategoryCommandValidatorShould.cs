using FluentAssertions;
using GlazySkin.Domain.UseCases.Category.DeleteCategory;

namespace GlazySkinBackend;

public class DeleteCategoryCommandValidatorShould
{
    private readonly DeleteCategoryCommandValidator sut;

    public DeleteCategoryCommandValidatorShould()
    {
        sut = new DeleteCategoryCommandValidator();
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new DeleteCategoryCommand(Guid.Parse("51EFA688-7537-44C0-8316-C7F6C4921523"));

        yield return new object[] { command with { categoryId = Guid.Empty } };
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailer_WhenCommandIsInvalid(DeleteCategoryCommand categoryCommand)
    {
        sut.Validate(categoryCommand).IsValid.Should().BeFalse(); }
}