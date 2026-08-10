using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using GlazySkin.Domain.Models;
using GlazySkin.Domain.UseCases.Cart.AddProductToCart;
using GlazySkin.Domain.UseCases.Cart.GetProdcutFromCart;
using GlazySkin.Domain.UseCases.Exceptions;
using GlazySkin.Domain.UseCases.Product.GetProduct;
using GlazySkinBackend.Domain.Models;
using MediatR;
using Moq;

public class AddProductToCartUseCaseShould
{
    private readonly Mock<IValidator<AddProductToCartCommand>> _validatorMock;
    private readonly Mock<ISender> _senderMock;
    private readonly Mock<IGetProductFromCartStorage> _getProductFromCartStorageMock;
    private readonly Mock<IAddProductToCartStorage> _addProductToCartStorageMock;
    private readonly AddProductToCartUseCase _sut;

    public AddProductToCartUseCaseShould()
    {
        _validatorMock = new Mock<IValidator<AddProductToCartCommand>>();
        _senderMock = new Mock<ISender>();
        _getProductFromCartStorageMock = new Mock<IGetProductFromCartStorage>();
        _addProductToCartStorageMock = new Mock<IAddProductToCartStorage>();

        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<AddProductToCartCommand>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _sut = new AddProductToCartUseCase(
            _validatorMock.Object, 
            _senderMock.Object, 
            _getProductFromCartStorageMock.Object, 
            _addProductToCartStorageMock.Object
        );
    }

    [Fact]
    public async Task AddNewProductToCart_WhenProductDoesNotExistInCart()
    {
       
        var cartId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var expectedResultId = Guid.NewGuid();
        
        var command = new AddProductToCartCommand(cartId, categoryId, productId);
        var productDto = new ProductDto { Id = productId, CategoryId = categoryId, Price = 15 };

        _senderMock
            .Setup(s => s.Send(It.IsAny<GetProductQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(productDto);

        
        _getProductFromCartStorageMock
            .Setup(c => c.GetCartProduct(cartId, productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CartProductDto?)null);

        _addProductToCartStorageMock
            .Setup(s => s.AddProduct(cartId, productId, productDto.Price, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResultId);

        var result = await _sut.Handle(command, CancellationToken.None);

        result.Should().Be(expectedResultId); 
        _addProductToCartStorageMock.Verify(s => s.AddProduct(cartId, productId, productDto.Price, It.IsAny<CancellationToken>()), Times.Once);
        _addProductToCartStorageMock.Verify(s => s.IncrementToExisingProduct(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task IncrementProductQuantity_WhenProductAlreadyExistsInCart()
    {
        
        var cartId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var expectedResultId = Guid.NewGuid();
        
        var command = new AddProductToCartCommand(cartId, categoryId, productId);
        var productDto = new ProductDto { Id = productId, CategoryId = categoryId, Price = 15 };
        var cartProductDto = new CartProductDto { Price = 15 }; // Продукт уже есть

        _senderMock
            .Setup(s => s.Send(It.IsAny<GetProductQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(productDto);

        _getProductFromCartStorageMock
            .Setup(c => c.GetCartProduct(cartId, productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cartProductDto);

        _addProductToCartStorageMock
            .Setup(s => s.IncrementToExisingProduct(cartId, productId, cartProductDto.Price, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResultId);
        
        var result = await _sut.Handle(command, CancellationToken.None);

        result.Should().Be(expectedResultId); 
        _addProductToCartStorageMock.Verify(s => s.IncrementToExisingProduct(cartId, productId, cartProductDto.Price, It.IsAny<CancellationToken>()), Times.Once);
        _addProductToCartStorageMock.Verify(s => s.AddProduct(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ThrowProductNotFoundException_WhenProductDoesNotExist()
    {
        
        var command = new AddProductToCartCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        
        _senderMock
            .Setup(s => s.Send(It.IsAny<GetProductQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        await _sut.Invoking(c => c.Handle(command, CancellationToken.None)).Should()
            .ThrowAsync<ProductNotFoundException>(); 
    }
}
