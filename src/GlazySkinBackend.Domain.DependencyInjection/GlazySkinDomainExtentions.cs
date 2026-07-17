using FluentValidation;
using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.GetCategories;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Category.Product;
using GlazySkin.Domain.UseCases.Category.UpdateCategoryPartially;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using GlazySkin.Domain.UseCases.User;
using GlazySkinBackend.Domain.Models;
using Microsoft.Extensions.DependencyInjection;


namespace GlazySkinBackend.Domain.DependencyInjection;

public static class GlazySkinDomainExtentions
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CategoryDto>(includeInternalTypes: true);

        services.AddMediatR(ctf => ctf
            .AddOpenBehavior(typeof(MetricsPiplineBehavior<,>))
            .AddOpenBehavior(typeof(ValidationPiplineBehavior<,>))
            .RegisterServicesFromAssemblyContaining<CategoryDto>());

        services
            .AddScoped<IGetOrdersUseCase, GetOrdersUseCase>()
            .AddScoped<IUpdateCategoryPartiallyUseCase, UpdateCategoryPatiallyUseCase>();

        services
            .AddScoped<IIntentionManager, IntentionManager>()
            .AddScoped<IIdentityProvider, IdentityProvider>()
            .AddScoped<IIdentitySetter, IdentityProvider>(); 
        
        
        services.AddScoped<IPasswordManager, PasswordManager>();
        services.AddScoped<ISymmetricDecryptor, AesSymmetricEncryptorDecryptor>();
        services.AddScoped<ISymmetricEncryptor, AesSymmetricEncryptorDecryptor>();

        services.AddSingleton<DomainMetrics>();


        services.AddScoped<IIntentionResolver, CategoryIntentionResolvers>(); 
        services.AddScoped<IIntentionResolver, ProductIntentionResolver>();
        services.AddScoped<IIntentionResolver, OrderIntentionResolver>();
        services.AddScoped<IIntentionResolver, UserIntentionResolver>();
        
        

        services.AddScoped<IAuthenticationService, AuthenticationService>();
        
        return services; 
    }
}