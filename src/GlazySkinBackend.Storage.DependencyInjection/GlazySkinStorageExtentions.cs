using System.Reflection;
using GlazySkin.Domain;
using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.UseCases.Cart;
using GlazySkin.Domain.UseCases.Cart.AddProductToCart;
using GlazySkin.Domain.UseCases.Cart.DeleteProductFromCart;
using GlazySkin.Domain.UseCases.Cart.DeleteProductsFromCart;
using GlazySkin.Domain.UseCases.Cart.GetProdcutFromCart;
using GlazySkin.Domain.UseCases.Category.CreateCategory;
using GlazySkin.Domain.UseCases.Category.DeleteCategory;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkin.Domain.UseCases.Category.UpdateCategory;
using GlazySkin.Domain.UseCases.Category.UpdateCategoryPartially;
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
using GlazySkin.Domain.UseCases.User.DeleteUser;
using GlazySkin.Domain.UseCases.User.GetUser;
using GlazySkin.Domain.UseCases.User.GetUsers;
using GlazySkin.Domain.UseCases.User.SignIn;
using GlazySkin.Domain.UseCases.User.SignOn;
using GlazySkin.Domain.UseCases.User.SignOut;
using GlazySkin.Domain.UseCases.User.UpdateUser;
using GlazySkinBackend.Storage.Storages;
using GlazySkinBackend.Storage.Storages.CartStorage;
using GlazySkinBackend.Storage.Storages.CategoryStorage;
using GlazySkinBackend.Storage.Storages.OrderStorage;
using GlazySkinBackend.Storage.Storages.UserStorage;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Storages.CartStorage;
using GlazySkinBackend.Stroage.Storages.CategoryStorage;
using GlazySkinBackend.Stroage.Storages.ProductStorage;
using Microsoft.Extensions.DependencyInjection;
using GetProductsStorage = GlazySkinBackend.Stroage.Storages.ProductStorage.GetProductsStorage;

namespace GlazySkinBackend.Storage.DependencyInjection;

public static class GlazySkinStorageExtentions
{
    public static IServiceCollection AddStorageServices(this IServiceCollection service, string connectionString)
    {
        service
            .AddScoped<IGetCategoriesStorage, GetCategoriesStorage>()
            .AddScoped<IGetOrdersStorage, GetOrdersStorage>()
            .AddScoped<IGetProductsStorage, GetProductsStorage>()
            .AddScoped<IGetUsersStorage, GetUsersStorage>();
        
        service
            .AddScoped<IGetCategoryStorage, GetCategoryStorage>()
            .AddScoped<IGetOrderStorage, GetOrderStorage>()
            .AddScoped<IGetProductStorage, GetProductStorage>()
            .AddScoped<IGetUserStorage, GetUserStorage>();

        service
            .AddScoped<ICreateCategoryStorage, CreateCategoryStorage>()
            .AddScoped<ICreateCartStorage, CreateCartStorage>()
            .AddScoped<ICreateOrderStorage, CreateOrderStorage>()
            .AddScoped<IUpdateCategoryStorage, UpdateCategoryStorage>()
            .AddScoped<ICreateProductStorage, CreateProductStorage>();

        service
            .AddScoped<IUpdateOrderStorage, UpdateOrderStorage>()
            .AddScoped<IUpdateProductStorage, UpdateProductStorage>()
            .AddScoped<IUpdateUserStorage, UpdateUserStorage>()
            .AddScoped<IGetOrdersStorage, GetOrdersStorage>();
        
        
        service
            .AddScoped<IDeleteCategoryStorage, DeleteCategoryStorage>()
            .AddScoped<IDeleteOrderStorage, DeleteOrderStorage>()
            .AddScoped<IDeleteProductStorage, DeleteProductStorage>()
            .AddScoped<IDeleteUserStorage, DeleteUserStorage>()
            .AddScoped<IUpdateCategoryPartiallyStorage, UpdatePartiallyCategoryStorage>();
        
        service
            .AddScoped<IMomentProvider, MomentProvider>()
            .AddScoped<IGuidFactory, GuidFactory>();

        service.AddScoped<IGetCategoryForDelete, GetCategoryStorage>();
        
        service.AddSqlServer<GlazySkinDbContext>(connectionString,
            b => b.MigrationsAssembly(nameof(GlazySkinBackend)));

        service.AddAutoMapper(config => config.AddMaps(Assembly.GetAssembly(typeof(GlazySkinDbContext)))); 

        service.AddScoped<ISignOnStorage, SignOnStorage>();
        service.AddScoped<ISignInStorage, SignInStorage>();
        service.AddScoped<ISignOutStorage, SignOutStorage>(); 
        
        service.AddScoped<IAddProductToCartStorage, AddProductToCartStorage>();
        service.AddScoped<GlazySkin.Domain.UseCases.Cart.GetProductsFromCart.IGetProductsFromCartStorage, GetProductsFromCartStorage>();
        service.AddScoped<IGetProductFromCartStorage, GetProductFromCartStorage>();
        service.AddScoped<IDeleteProductFromCartStorage, DeleteProductFromCartStorage>();
        service.AddScoped<IDeleteProcutsFromCartStorage, DeleteProductsFromCartStorage>(); 
        
        service.AddScoped<IUnitOfWork>(sp => new UnitOfWork(sp));
        service.AddScoped<IAuthenticationStorage, AuthenticationStorage>(); 

        return service;
    }
}