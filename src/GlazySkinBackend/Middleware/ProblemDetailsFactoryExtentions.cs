using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GlazySkinBackend.Middleware;

public static class ProblemDetailsFactoryExtentions
{
    public static ProblemDetails CreateCategory(this ProblemDetailsFactory problemDetailsFactory, HttpContext context,
        IntentionManagerException intentionManagerException)
    {
        return problemDetailsFactory.CreateProblemDetails(context, StatusCodes.Status403Forbidden, "Authorization Faild!",
            detail: intentionManagerException.Message); 
    }

    public static ProblemDetails CreateCategory(this ProblemDetailsFactory problemDetailsFactory, HttpContext context,
        DomainException domainException)
    {
        var problemDetails = domainException switch
        {
            CategoryNotFoundException categoryNotFoundException=> problemDetailsFactory.CreateProblemDetails(context, StatusCodes.Status410Gone, "Category not found!", detail: categoryNotFoundException.Message),
            ProductNotFoundException productNotFoundException=> problemDetailsFactory.CreateProblemDetails(context, StatusCodes.Status410Gone, "Product not found!", detail: productNotFoundException.Message),
        };

        return problemDetails;
    }

    public static ProblemDetails CreateCategory(this ProblemDetailsFactory problemDetailsFactory, HttpContext context,
        ValidationException validationException)
    {

        var modeleStateDictionary = new ModelStateDictionary(); 
        
        foreach (var error in validationException.Errors)
        {
            modeleStateDictionary.AddModelError(error.PropertyName, error.ErrorCode);
        }
        return problemDetailsFactory.CreateProblemDetails(context, StatusCodes.Status400BadRequest, "Validation Faild!",
            detail: validationException.Message); 
    }
    
}