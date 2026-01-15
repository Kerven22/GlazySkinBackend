using FluentValidation;
using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Authorization;
using GlazySkin.Domain.Monitoring;
using GlazySkin.Domain.UseCases.Category;
using GlazySkin.Domain.UseCases.Category.CreateCategory;
using GlazySkin.Domain.UseCases.Category.DeleteCategory;
using GlazySkin.Domain.UseCases.Category.GetCategories;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.Order;
using GlazySkin.Domain.UseCases.Category.Product;
using GlazySkin.Domain.UseCases.Category.UpdateCategory;
using GlazySkin.Domain.UseCases.Order;
using GlazySkin.Domain.UseCases.Order.CreateOrder;
using GlazySkin.Domain.UseCases.Order.DeleteOreder;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using GlazySkin.Domain.UseCases.Order.UpdateOrder;
using GlazySkin.Domain.UseCases.Product.CreateProduct;
using GlazySkin.Domain.UseCases.Product.DeleteProduct;
using GlazySkin.Domain.UseCases.Product.GetProduct;
using GlazySkin.Domain.UseCases.Product.GetProducts;
using GlazySkin.Domain.UseCases.Product.UpdateProduc;
using GlazySkin.Domain.UseCases.ProductUseCases.Models;
using GlazySkin.Domain.UseCases.User;
using GlazySkin.Domain.UseCases.User.DeleteUser;
using GlazySkin.Domain.UseCases.User.GetUser;
using GlazySkin.Domain.UseCases.User.GetUsers;
using GlazySkin.Domain.UseCases.User.SignIn;
using GlazySkin.Domain.UseCases.User.SignOn;
using GlazySkin.Domain.UseCases.User.UpdateUser;
using GlazySkinBackend.Domain.Models;
using Microsoft.Extensions.DependencyInjection;


namespace GlazySkinBackend.Domain.DependencyInjection;

public static class GlazySkinDomainExtentions
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CategoryDto>(includeInternalTypes: true);
        
        services
            .AddScoped<IGetCategoriesUseCase, GetCategoriesUseCase>()
            .AddScoped<IGetOrdersUseCase, GetOrdersUseCase>()
            .AddScoped<IGetProductsUseCase, GetProductsUseCase>()
            .AddScoped<IGetUsersUseCase, GetUsersUseCase>();
        
        services
            .AddScoped<IGetCategoryUseCase, GetCategoryUseCase>()
            .AddScoped<IGetOrderUseCase, GetOrderUseCase>()
            .AddScoped<IGetProductUseCase, GetProductUseCase>()
            .AddScoped<IGetUserUseCase, GetUserUseCase>();
        
        services
            .AddScoped<ICreateCategoryUseCase, CreateCategoryUseCase>()
            .AddScoped<ICreateOrderUseCase, CreateOrderUseCase>()
            .AddScoped<ICreateProductUseCase, CreateProductUseCase>();

        services
            .AddScoped<IUpdateCategoryUseCase, UpdateCategoryUseCase>()
            .AddScoped<IUpdateOrderUseCase, UpdateOrderUseCase>()
            .AddScoped<IUpdateProductUseCase, UpdateProductUseCase>()
            .AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();

        services
            .AddScoped<IDeleteCategoryUseCase, DeleteCategoryUseCase>()
            .AddScoped<IDeleteOrderUseCase, DeleteOrderUseCase>()
            .AddScoped<IDeleteProductUseCase, DeleteProductUseCase>()
            .AddScoped<IDeleteUserUseCase, DeleteUserUseCase>();
        
        services
            .AddScoped<ISignInUseCase, SignInUseCase>()
            .AddScoped<ISignOnUseCase, SignOnUseCase>();

        services
            .AddScoped<IIntentionManager, IntentionManager>()
            .AddScoped<IIdentityProvider, IdentityProvider>(); 
        
        
        services.AddScoped<IPasswordManager, PasswordManager>();
        services.AddScoped<ISymmetricDecryptor, AesSymmetricEncryptorDecryptor>();
        services.AddScoped<ISymmetricEncryptor, AesSymmetricEncryptorDecryptor>();

        services.AddSingleton<DomainMetrics>();


        services.AddScoped<IIntentionResolver, CategoryIntentionResolvers>(); 
        services.AddScoped<IIntentionResolver, ProductIntentionResolver>();
        services.AddScoped<IIntentionResolver, OrderIntentionResolver>();
        services.AddScoped<IIntentionResolver, UserIntentionResolver>();
        
        return services; 
    }
}