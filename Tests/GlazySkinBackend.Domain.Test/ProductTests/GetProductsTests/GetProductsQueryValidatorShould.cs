using FluentAssertions;
using GlazySkin.Domain.UseCases.Product.GetProducts;

namespace GlazySkinBackend.ProductTests.GetProductsTests;

public class GetProductsQueryValidatorShould
{
     private readonly GetProductsQueryValidator sut;


     public GetProductsQueryValidatorShould()
     {
          sut = new GetProductsQueryValidator(); 
     }

     [Fact]
     public void ReturnFailure_WhenQueryIsInvalid()
     {
          var query = new GetProductsQuery(Guid.Empty);
          var actual = sut.Validate(query);
          actual.IsValid.Should().BeFalse(); 
     }
}