using FluentValidation;
using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.DeleteProductsFromCart;

public class DeleteProdcutsFromCartUseCase(
    IValidator<DeleteProductsFromCartCommand> _validator,
    IDeleteProcutsFromCartStorage _storage): IRequestHandler<DeleteProductsFromCartCommand>
{
    public async Task Handle(DeleteProductsFromCartCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken); 
        await _storage.DeleteProdcutsFromCart(request.cartId, cancellationToken); 
    }
}