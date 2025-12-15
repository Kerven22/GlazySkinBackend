using GlazySkin.Domain;
using GlazySkin.Domain.UseCases.CategoryUseCase.CreateCategoryUseCase;
using GlazySkin.Domain.UseCases.CategoryUseCase.GetCategoryUseCase;
using GlazySkin.Domain.UseCases.CategoryUseCase.GetSingleCategoryUseCase;
using GlazySkinBackend.Stroage.Storage;
using GlazySkinBackend.Stroage.Storage.CategoryStorage;
using GlazySkinBackend.Stroage.Storages;
using Microsoft.Extensions.DependencyInjection;

namespace GlazySkinBackend.Storage.DependencyInjection;

public static class GlazySkinStorageExtentions
{
    public static IServiceCollection AddStorageServices(this IServiceCollection service)
    {
        service
            .AddScoped<IGetCategoryStorage, GetCategoryStorage>()
            .AddScoped<ICreateCategoryStorage, CreateCategoryStorage>()
            .AddScoped<IGetSingleCategoryStorage, GetSingleCategoryStorage>()
            .AddScoped<IGuidFactory, GuidFactory>();

        service.AddScoped<IUnitOfWork>(sp => new UnitOfWork(sp)); 

        return service;
    }
}