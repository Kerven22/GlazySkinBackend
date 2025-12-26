using FluentAssertions;
using GlazySkin.Domain.UseCases.Product.CreateProduct;
using GlazySkin.Domain.UseCases.ProductUseCases.Models;

namespace GlazySkinBackend;

public class ProductCommandValidatorShould
{
    private readonly CreateProductCommandValidator sut;

    public ProductCommandValidatorShould()
    {
        sut = new CreateProductCommandValidator(); 
    }

    [Fact]
    public async Task ReturnTrue_WhenCommandIsValid()
    {
        var categoryId = Guid.Parse("0A484B08-96B3-401A-82C4-264B9EEAB139");
        var actual = await sut.ValidateAsync(new CreateProductCommand(categoryId,"hello", 23.4m));
        
        actual.IsValid.Should().BeTrue();
    }


    public static IEnumerable<object[]> GetInvalidResult()
    {
        var categoryId = Guid.Parse("0A484B08-96B3-401A-82C4-264B9EEAB139");
        var command = new CreateProductCommand(categoryId,"Anti-Age", 45.5m);
        yield return new object[] { command with { Name = "" } };
        yield return new object[] { command with { Name = string.Empty } };
        yield return new object[] { command with { price = -1 } };
    }

    [Theory]
    [MemberData(nameof(GetInvalidResult))]
    public void ReturnFalse_WhenCommandIsInvalid(CreateProductCommand createProductCommand)
    {
        var actual = sut.Validate(createProductCommand);
        actual.IsValid.Should().BeFalse();
    }
}