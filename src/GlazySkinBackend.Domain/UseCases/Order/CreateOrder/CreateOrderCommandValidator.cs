using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

public class CreateOrderCommandValidator:AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
    }
}