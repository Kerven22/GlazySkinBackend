using FluentAssertions;
using GlazySkin.Domain.UseCases.Cart.AddProductToCart;

namespace GlazySkinBackend.CartTests.AddProductToCart;

public class AddProductToCartCommandValidatorShould
{
    private readonly AddProductToCartCommandValidator sut;

    public AddProductToCartCommandValidatorShould()
    {
        sut = new AddProductToCartCommandValidator(); 
    }
    
    public static IEnumerable<object[]> GetInvalidCommand()
    {
        var command = new AddProductToCartCommand(Guid.Parse("33F448B2-C005-4CCE-9600-FBC13340147D"),
            Guid.Parse("D4D8B207-0176-4019-B9AB-82B9C5046842"), 
            Guid.Parse("5552BB87-9197-4904-A9B6-D15D34C3A342"));
        yield return new object[]{ command with{categoryId = Guid.Empty}};
        yield return new object[]{ command with{productId = Guid.Empty}};
        yield return new object[]{ command with{cartId= Guid.Empty}};
    }

    [Theory]
    [MemberData(nameof(GetInvalidCommand))]
    public void ReturnFailer_WhenCommandIsInvalid(AddProductToCartCommand command)
    {
        var actual = sut.Validate(command);
        actual.IsValid.Should().BeFalse(); 
    }

    [Fact]
    public void ReturnSucces_WhenCommandIsValid()
    {
        var command = new AddProductToCartCommand(Guid.Parse("33F448B2-C005-4CCE-9600-FBC13340147D"),
            Guid.Parse("D4D8B207-0176-4019-B9AB-82B9C5046842"), 
            Guid.Parse("5552BB87-9197-4904-A9B6-D15D34C3A342"));

        var actual = sut.Validate(command);
        actual.IsValid.Should().BeTrue(); 
    }
}