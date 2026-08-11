using FluentAssertions;
using GlazySkin.Domain.UseCases.Product.UpdateProduc;

namespace GlazySkinBackend;

public class UpdateProductCommandValidatorShould
{
    private readonly UpdateProductCommandValidator sut;

    public UpdateProductCommandValidatorShould()
    {
        sut = new UpdateProductCommandValidator(); 
    }

    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new UpdateProductCommand(Guid.Parse("2145B1CE-BC21-48EC-83EC-F3BF6F05B840"),
            Guid.Parse("D29CB66D-454D-4043-8F1A-37D5E2E5BA79"), "Anti-sun", 15);

        yield return new object[] { command with { CategoryId = Guid.Empty } }; 
        yield return new object[] { command with { ProductId = Guid.Empty } }; 
        yield return new object[] { command with { Name = string.Empty} }; 
        yield return new object[] { command with { Price = 0} }; 
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailure_WhenCommandIsInvalid(UpdateProductCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse(); 
    }
}