using FluentValidation;
using MediatR;

namespace GlazySkin.Domain.UseCases;

internal class ValidationPiplineBehavior<TRequest, TRespons>:IPipelineBehavior<TRequest, TRespons> where TRequest: IRequest<TRespons>
{
    private readonly IValidator<TRequest> _validator;
    public ValidationPiplineBehavior(IValidator<TRequest> validator)
    {
        _validator = validator; 
    }
    public async Task<TRespons> Handle(TRequest request, RequestHandlerDelegate<TRespons> next, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request,cancellationToken);
        return await next.Invoke();
    }
}