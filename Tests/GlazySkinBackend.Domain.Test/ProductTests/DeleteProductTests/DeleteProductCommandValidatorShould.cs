using FluentAssertions;
using GlazySkin.Domain.UseCases.Product.DeleteProduct;

namespace GlazySkinBackend.ProductTests.DeleteProductTests;

public class DeleteProductCommandValidatorShould
{
    private readonly DeleteProductCommandValidator sut;

    public DeleteProductCommandValidatorShould()
    {
        sut = new DeleteProductCommandValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new DeleteProductCommand(Guid.Parse("ABDB8986-64C5-4E1F-96EE-34A887E4CB64"),
            Guid.Parse("B6C20D27-F588-4C48-B2E1-DCC1A567DDFA"));

        yield return new object[] { command with { CategoryId = Guid.Empty } };
        yield return new object[] { command with { ProductId = Guid.Empty } };
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailure_WhenCommandIsInvalid(DeleteProductCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse(); 
    }
}