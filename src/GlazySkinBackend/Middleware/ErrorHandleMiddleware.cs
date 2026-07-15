using System.Security.Cryptography.X509Certificates;
using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GlazySkinBackend.Middleware;

public class ErrorHandleMiddleware
{
    private readonly RequestDelegate _next;
    public ErrorHandleMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ILogger<ErrorHandleMiddleware> _logger,
        ProblemDetailsFactory problemDetailsFactory)
    {
        try
        {
            _logger.LogInformation("path: {path}", context.Request.Path.Value);
            await _next.Invoke(context);
        }
        
        catch (Exception e)
        {
            _logger.LogError(e, "Error has happend with {Path} the message is {ErrorMessage}",context.Request.Path.Value, e.Message);
            ProblemDetails problemDetails; 
            switch (e)
            {
                case IntentionManagerException intentionManagerException:
                    problemDetails = problemDetailsFactory.CreateCategory(context, intentionManagerException);
                    break;
                case DomainException domainException:
                    problemDetails = problemDetailsFactory.CreateCategory(context, domainException);
                    _logger.LogError(e, "Domain exception accured");
                    break;
                case ValidationException validationException:
                    problemDetails = problemDetailsFactory.CreateCategory(context, validationException); 
                    _logger.LogError(e, "Validation Exception");
                    break; 
                default:
                    problemDetails = problemDetailsFactory.CreateProblemDetails(context, StatusCodes.Status500InternalServerError,
                        "interanl server error");
                    _logger.LogError(e, "Unhandled exception accured");
                    break;
            }
            
            context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(problemDetails, problemDetails.GetType());
        }
    }
}